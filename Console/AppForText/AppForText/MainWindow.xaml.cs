using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;

namespace AppForText;

public partial class MainWindow : Window
{
    private CancellationTokenSource _cts;

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void ProcessButton_Click(object sender, RoutedEventArgs e)
    {
        string inputText = InputTextBox.Text;
        if (string.IsNullOrWhiteSpace(inputText))
        {
            MessageBox.Show("Please enter some text to analyze!", "Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Dispatcher.Invoke(() =>
        {
            _cts = new CancellationTokenSource();
            ProcessButton.IsEnabled = false;
            CancelButton.IsEnabled = true;
        });

        try
        {
            string report = await Task.Run(() => AnalyzeText(inputText, _cts.Token), _cts.Token);

            if (RadioScreen.IsChecked == true)
            {
                Dispatcher.Invoke(() => OutputTextBox.Text = report);
            }
            else if (RadioFile.IsChecked == true)
            {
                Dispatcher.Invoke(() =>
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog
                    {
                        Filter = "Text Files (*.txt)|*.txt",
                        Title = "Save Report"
                    };
                    if (saveFileDialog.ShowDialog() == true)
                    {
                        File.WriteAllText(saveFileDialog.FileName, report);
                        MessageBox.Show("Report saved successfully!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                });
            }
        }
        catch (OperationCanceledException)
        {
            MessageBox.Show("Analysis was cancelled.", "Cancelled",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            Dispatcher.Invoke(() => MessageBox.Show($"Error during analysis: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error));
        }
        finally
        {
            Dispatcher.Invoke(() =>
            {
                ProcessButton.IsEnabled = true;
                CancelButton.IsEnabled = false;
                _cts?.Dispose();
                _cts = null;
            });
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        _cts?.Cancel();
    }

    private string AnalyzeText(string text, CancellationToken token)
    {
        int charCount = 0;
        int wordCount = 0;
        int sentenceCount = 0;
        int questionCount = 0;
        int exclamationCount = 0;

        if (RadioCharacters.IsChecked == true || RadioAll.IsChecked == true)
        {
            charCount = text.Length;
        }

        if (RadioWords.IsChecked == true || RadioAll.IsChecked == true)
        {
            wordCount = text.Split(new[] { ' ', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries).Length;
        }

        if (RadioSentence.IsChecked == true || RadioAll.IsChecked == true ||
            RadioQuestion.IsChecked == true || RadioExclamation.IsChecked == true)
        {
            string[] sentences = text.Split(new[] { '.', '!', '?' },
                StringSplitOptions.RemoveEmptyEntries);
            sentenceCount = sentences.Length;
        }

        if (RadioQuestion.IsChecked == true || RadioExclamation.IsChecked == true ||
            RadioAll.IsChecked == true)
        {
            int currentIndex = 0;
            for (int i = 0; i < text.Length; i++)
            {
                token.ThrowIfCancellationRequested();

                if (text[i] == '.' || text[i] == '!' || text[i] == '?')
                {
                    string sentence = text.Substring(currentIndex, i - currentIndex).Trim();
                    if (sentence.Length > 0)
                    {
                        if (text[i] == '?' && (RadioQuestion.IsChecked == true ||
                            RadioAll.IsChecked == true))
                        {
                            questionCount++;
                        }
                        else if (text[i] == '!' && (RadioExclamation.IsChecked == true ||
                            RadioAll.IsChecked == true))
                        {
                            exclamationCount++;
                        }
                    }
                    currentIndex = i + 1;
                }
            }
        }

        string report = "Report:\n";
        if (RadioAll.IsChecked == true)
        {
            report += $"Character count: {charCount}\n";
            report += $"Word count: {wordCount}\n";
            report += $"Sentence count: {sentenceCount}\n";
            report += $"Question sentence count: {questionCount}\n";
            report += $"Exclamation sentence count: {exclamationCount}\n";
        }
        else
        {
            if (RadioCharacters.IsChecked == true)
                report += $"Character count: {charCount}\n";
            if (RadioWords.IsChecked == true)
                report += $"Word count: {wordCount}\n";
            if (RadioSentence.IsChecked == true)
                report += $"Sentence count: {sentenceCount}\n";
            if (RadioQuestion.IsChecked == true)
                report += $"Question sentence count: {questionCount}\n";
            if (RadioExclamation.IsChecked == true)
                report += $"Exclamation sentence count: {exclamationCount}\n";
        }

        return report.TrimEnd('\n');
    }
}