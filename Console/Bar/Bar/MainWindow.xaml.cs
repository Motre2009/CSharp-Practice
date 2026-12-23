using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Bar;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        progressPanel.Children.Clear();

        if (int.TryParse(textBox.Text, out int count) && count > 0)
        {
            for (int i = 0; i < count; i++)
            {
                ProgressBar bar = new ProgressBar
                {
                    Minimum = 0,
                    Maximum = 100,
                    Height = 20,
                    Margin = new Thickness(5)
                };
                stackPanel.Children.Add(bar);
            }
        }
        else
        {
            MessageBox.Show("Enter number more then 0.", "Extencion", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        Brush[] colors =
        {
        Brushes.Red,
        Brushes.Green,
        Brushes.Blue,
        Brushes.Orange,
        Brushes.Purple,
        Brushes.Gold
        };

        foreach (var child in stackPanel.Children)
        {
            if (child is ProgressBar bar)
            {
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    Random rand = new Random();
                    int speed = rand.Next(50, 200);

                    Brush color = colors[rand.Next(colors.Length)];
                    Dispatcher.Invoke(() => bar.Foreground = color);

                    for (int i = 0; i <= 100; i++)
                    {
                        Dispatcher.Invoke(() => bar.Value = i);
                        Thread.Sleep(speed);
                    }
                });
            }
        }
    }
}