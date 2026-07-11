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
using Windows.UI.ApplicationSettings;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Library;

public sealed partial class MainWindow : Window
{
    private List<Book> books = new List<Book>();

    public MainWindow()
    {
        this.InitializeComponent();
        LoadSampleBooks();
    }

    private void LoadSampleBooks()
    {
        books = new List<Book>
            {
                new Book { Title = "Dune", Author = "Frank Herbert" },
                new Book { Title = "Sherlock Holmes", Author = "Arthur Conan Doyle" },
                new Book { Title = "Pride and Prejudice", Author = "Jane Austen" }
            };
        BooksList.ItemsSource = books;
    }

    private void AddBookButton_Click(object sender, RoutedEventArgs e)
    {
        books.Add(new Book { Title = $"Book {books.Count + 1}", Author = "Author" });
        BooksList.ItemsSource = null;
        BooksList.ItemsSource = books;
    }

    private void CategoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            string category = button.Content.ToString();
            BooksList.ItemsSource = null;
            BooksList.ItemsSource = books;
        }
    }
}