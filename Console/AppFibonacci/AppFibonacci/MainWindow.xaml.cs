using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppFibonacci;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void StartButton_Click(object sender, RoutedEventArgs e)
    {
        FibonacciNumbers.Items.Clear();

        if (!int.TryParse(textBox1.Text, out int limit) || limit < 0)
        {
            MessageBox.Show("Please enter a valid non-negative integer.");
            return;
        }

        Thread thread = new Thread(() =>
        {
            foreach (var number in CalculateFibonacci(limit))
            {
                Dispatcher.Invoke(() => FibonacciNumbers.Items.Add(number));
                Thread.Sleep(100);
            }
        });

        thread.IsBackground = true;
        thread.Start();
    }

    private List<long> CalculateFibonacci(int limit)
    {
        List<long> result = new();

        long a = 0, b = 1;
        while (a <= limit)
        {
            result.Add(a);
            long temp = a + b;
            a = b;
            b = temp;
        }

        return result;
    }
}