using System;
using System.Threading;
using System.Windows;

namespace AppForPrimeNumbers;
public partial class MainWindow : Window
{
    private Thread? primeThread;
    private Thread? fibonacciThread;
    private bool stopPrimes = false;
    private bool stopFibonacci = false;

    public MainWindow()
    {
        InitializeComponent();
    }

    private static bool IsPrime(int number)
    {
        if (number <= 1) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;

        var boundary = (int)Math.Floor(Math.Sqrt(number));
        for (int i = 3; i <= boundary; i += 2)
            if (number % i == 0)
                return false;
        return true;
    }

    private void ButtonStart_Click(object sender, RoutedEventArgs e)
    {
        int start = string.IsNullOrWhiteSpace(TextBoxStart.Text) ? 2 : int.Parse(TextBoxStart.Text);
        int end = string.IsNullOrWhiteSpace(TextBoxEnd.Text) ? 100000 : int.Parse(TextBoxEnd.Text);

        stopPrimes = false;
        ListBoxPrimes.Items.Clear();

        primeThread = new Thread(() =>
        {
            for (int i = start; i <= end; i++)
            {
                if (stopPrimes) break; 
                if (IsPrime(i))
                {
                    Dispatcher.Invoke(() => ListBoxPrimes.Items.Add(i));
                    Thread.Sleep(50); 
                }
            }
        });
        primeThread.Start();
    }

    private void ButtonCancelPrimes_Click(object sender, RoutedEventArgs e)
    {
        stopPrimes = true;
    }

    private void Fibonacci_Click(object sender, RoutedEventArgs e)
    {
        int count = string.IsNullOrWhiteSpace(TextBoxFibCount.Text) ? 10 : int.Parse(TextBoxFibCount.Text);

        stopFibonacci = false;
        FibonacciNumbers.Items.Clear();

        fibonacciThread = new Thread(() =>
        {
            long a = 0, b = 1;
            Dispatcher.Invoke(() => FibonacciNumbers.Items.Add(a));
            Dispatcher.Invoke(() => FibonacciNumbers.Items.Add(b));

            for (int i = 2; i < count; i++)
            {
                if (stopFibonacci) break; 
                long next = a + b;
                a = b;
                b = next;

                Dispatcher.Invoke(() => FibonacciNumbers.Items.Add(next));
                Thread.Sleep(200);
            }
        });
        fibonacciThread.Start();
    }

    private void ButtonCancelFib_Click(object sender, RoutedEventArgs e)
    {
        stopFibonacci = true;
    }
}
