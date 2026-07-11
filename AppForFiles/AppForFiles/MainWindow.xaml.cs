using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace AppForFiles
{
    public partial class MainWindow : Window
    {
        private List<string> report = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Analyze_Click(object sender, RoutedEventArgs e)
        {
            string source = SourcePath.Text.Trim();
            string destination = DestinationPath.Text.Trim();

            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(destination))
            {
                ShowError("Please enter both source and destination paths.");
                return;
            }

            if (!IsDirectoryAccessible(source))
            {
                ShowError("Source directory is not accessible or does not exist.");
                return;
            }

            try
            {
                Directory.CreateDirectory(destination);
            }
            catch (Exception ex)
            {
                ShowError($"Cannot create destination directory: {ex.Message}");
                return;
            }

            Analyze.IsEnabled = false;
            SaveReport.IsEnabled = false;
            report.Clear();
            Output.Text = "Processing files...\n";

            try
            {
                await ProcessFilesAsync(source, destination);
                Output.Text += "\nDone! Files analyzed and moved.";
                SaveReport.IsEnabled = true;
            }
            catch (Exception ex)
            {
                Output.Text += $"\nError: {ex.Message}";
            }
            finally
            {
                Analyze.IsEnabled = true;
            }
        }

        private async Task ProcessFilesAsync(string source, string destination)
        {
            await Task.Run(() =>
            {
                int totalFiles = 0, movedFiles = 0, duplicates = 0;
                var fileHashes = new Dictionary<string, string>();

                string[] files = GetAccessibleFiles(source);
                totalFiles = files.Length;

                foreach (string file in files)
                {
                    try
                    {
                        string hash = GetFileHash(file);
                        if (fileHashes.ContainsKey(hash))
                        {
                            duplicates++;
                            report.Add($"Duplicate: {file} (matches {fileHashes[hash]})");
                        }
                        else
                        {
                            fileHashes.Add(hash, file);
                        }
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        report.Add($"Access denied to {file}: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        report.Add($"Error processing {file}: {ex.Message}");
                    }
                }

                foreach (string file in fileHashes.Values)
                {
                    try
                    {
                        string relativePath = Path.GetRelativePath(source, file);
                        string destPath = Path.Combine(destination, relativePath);
                        Directory.CreateDirectory(Path.GetDirectoryName(destPath));
                        File.Move(file, destPath);
                        movedFiles++;
                        report.Add($"Moved: {file} -> {destPath}");
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        report.Add($"Access denied moving {file}: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        report.Add($"Error moving {file}: {ex.Message}");
                    }
                }

                report.Add("\nSummary:");
                report.Add($"Total files: {totalFiles}");
                report.Add($"Duplicates found: {duplicates}");
                report.Add($"Files moved: {movedFiles}");

                Dispatcher.Invoke(() => Output.Text += string.Join("\n", report));
            });
        }

        private string[] GetAccessibleFiles(string source)
        {
            try
            {
                return Directory.GetFiles(source, "*.*", SearchOption.AllDirectories);
            }
            catch (UnauthorizedAccessException ex)
            {
                report.Add($"Access denied to some directories in {source}: {ex.Message}");
                try
                {
                    return Directory.GetFiles(source, "*.*", SearchOption.TopDirectoryOnly);
                }
                catch (Exception ex2)
                {
                    report.Add($"Failed to access {source}: {ex2.Message}");
                    return Array.Empty<string>();
                }
            }
            catch (Exception ex)
            {
                report.Add($"Error accessing {source}: {ex.Message}");
                return Array.Empty<string>();
            }
        }

        private string GetFileHash(string filePath)
        {
            using var md5 = MD5.Create();
            using var stream = File.OpenRead(filePath);
            byte[] hash = md5.ComputeHash(stream);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }

        private void SaveReport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt",
                FileName = "FileReport.txt"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    File.WriteAllLines(dialog.FileName, report);
                    MessageBox.Show("Report saved!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    ShowError($"Error saving report: {ex.Message}");
                }
            }
        }

        private bool IsDirectoryAccessible(string path)
        {
            try
            {
                Directory.GetDirectories(path); 
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}