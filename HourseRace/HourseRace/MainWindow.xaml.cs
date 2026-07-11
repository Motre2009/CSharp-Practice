using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HourseRace;

public partial class MainWindow : Window
{
    private List<string> results = new();
    private object lockObj = new();

    public MainWindow()
    {
        InitializeComponent();
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        results.Clear();

        foreach (var child in Bar.Children)
        {
            if (child is ProgressBar bar)
            {
                bar.Value = 0;

                ThreadPool.QueueUserWorkItem(_ =>
                {
                    Random rand = new Random();
                    int speed = rand.Next(50, 200);

                    for (int i = 0; i <= 100; i++)
                    {
                        Dispatcher.Invoke(() => bar.Value = i);
                        Thread.Sleep(speed);
                    }
                });
            }
        }
    }

    private void ProgressBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (sender is ProgressBar bar)
        {
            if (bar.Value == 100)
            {
                Dispatcher.Invoke(() =>
                {
                    lock (lockObj)
                    {
                        results.Add(bar.Name);
                        if (results.Count == 5)
                        {
                            string table = string.Join("\n", results.Select((h, i) => $"{i + 1}. {h}"));
                            MessageBox.Show(table, "Results");
                        }
                    }
                });

            }
        }
    }
}