using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CalculatorWINUI;

/// <summary>
/// An empty window that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class MainWindow : Window
{
    private string currentInput = "";
    private string expression = "";

    public MainWindow()
    {
        this.InitializeComponent();
    }

    private void NumberClick(object sender, RoutedEventArgs e)
    {
        Button button = (Button)sender;
        string num = button.Content.ToString();

        if (currentInput == "0" && num != ".")
            return;

        if (num == "." && (currentInput.Contains(".") || currentInput == ""))
            return;

        currentInput += num;
        UpdateDisplay();
    }

    private void OperatorClick(object sender, RoutedEventArgs e)
    {
        Button button = (Button)sender;
        string op = button.Content.ToString();

        if (string.IsNullOrEmpty(currentInput) && expression.Length > 0)
            return;

        expression += currentInput + " " + op + " ";
        currentInput = "";
        UpdateDisplay();
    }

    private void ClearEntry(object sender, RoutedEventArgs e)
    {
        currentInput = "";
        UpdateDisplay();
    }

    private void ClearAll(object sender, RoutedEventArgs e)
    {
        currentInput = "";
        expression = "";
        UpdateDisplay();
    }

    private void DeleteLastChar(object sender, RoutedEventArgs e)
    {
        if (currentInput.Length > 0)
        {
            currentInput = currentInput.Substring(0, currentInput.Length - 1);
            UpdateDisplay();
        }
    }

    private void Calculate(object sender, RoutedEventArgs e)
    {
        try
        {
            string fullExpression = expression + currentInput;
            double result = EvaluateExpression(fullExpression);
            expression = "";
            currentInput = result.ToString();
            UpdateDisplay();
        }
        catch
        {
            currentInput = "Error";
            UpdateDisplay();
        }
    }

    private double EvaluateExpression(string expr)
    {
        expr = expr.Replace("×", "*").Replace("÷", "/"); // Исправление ошибки

        return Convert.ToDouble(new System.Data.DataTable().Compute(expr, null));
    }

    private void UpdateDisplay()
    {
        PreviousExpression.Text = expression;
        CurrentNumber.Text = currentInput;
    }
}
