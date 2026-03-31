using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using LibraryApp.Models;

namespace LibraryApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<Book> Books { get; } = new();
    public ObservableCollection<Book> FilteredBooks { get; } = new();

    private string _searchTitle = string.Empty;
    public string SearchTitle
    {
        get => _searchTitle;
        set
        {
            _searchTitle = value;
            OnPropertyChanged();
            FilterBooks();
        }
    }

    private string _searchAuthor = string.Empty;
    public string SearchAuthor
    {
        get => _searchAuthor;
        set
        {
            _searchAuthor = value;
            OnPropertyChanged();
            FilterBooks();
        }
    }

    private string _searchGenre = string.Empty;
    public string SearchGenre
    {
        get => _searchGenre;
        set
        {
            _searchGenre = value;
            OnPropertyChanged();
            FilterBooks();
        }
    }

    // Add book fields
    public string NewTitle { get; set; } = string.Empty;
    public string NewAuthors { get; set; } = string.Empty; // Comma-separated
    public string NewGenres { get; set; } = string.Empty; // Comma-separated
    public int NewPublishYear { get; set; }
    public string NewISBN { get; set; } = string.Empty;
    public int NewQuantity { get; set; }

    public RelayCommand AddBookCommand { get; }

    public MainWindowViewModel()
    {
        // Sample data
        var author1 = new Author { Id = 1, FirstName = "Лев", LastName = "Толстой", BirthDate = new DateTime(1828, 9, 9), Country = "Россия" };
        var genre1 = new Genre { Id = 1, Name = "Роман", Description = "Художественная литература" };
        var book1 = new Book { Id = 1, Title = "Война и мир", PublishYear = 1869, ISBN = "123456789", QuantityInStock = 5 };
        book1.Authors.Add(author1);
        book1.Genres.Add(genre1);
        author1.Books.Add(book1);
        genre1.Books.Add(book1);
        Books.Add(book1);
        
        var author2 = new Author { Id = 2, FirstName = "Фёдор", LastName = "Достоевский", BirthDate = new DateTime(1821, 11, 11), Country = "Россия" };
        var genre2 = new Genre { Id = 2, Name = "Психологический роман", Description = "Психологическая литература" };
        var book2 = new Book { Id = 2, Title = "Преступление и наказание", PublishYear = 1866, ISBN = "987654321", QuantityInStock = 3 };
        book2.Authors.Add(author2);
        book2.Genres.Add(genre2);
        author2.Books.Add(book2);
        genre2.Books.Add(book2);
        Books.Add(book2);

        FilteredBooks = new ObservableCollection<Book>(Books);

        AddBookCommand = new RelayCommand(AddBook);
    }

    private void FilterBooks()
    {
        var filtered = Books.Where(b =>
            (string.IsNullOrEmpty(SearchTitle) || b.Title.Contains(SearchTitle, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(SearchAuthor) || b.Authors.Any(a => a.FullName.Contains(SearchAuthor, StringComparison.OrdinalIgnoreCase))) &&
            (string.IsNullOrEmpty(SearchGenre) || b.Genres.Any(g => g.Name.Contains(SearchGenre, StringComparison.OrdinalIgnoreCase)))
        );
        FilteredBooks.Clear();
        foreach (var book in filtered)
        {
            FilteredBooks.Add(book);
        }
    }

    private void AddBook()
    {
        if (string.IsNullOrWhiteSpace(NewTitle) || string.IsNullOrWhiteSpace(NewAuthors) || string.IsNullOrWhiteSpace(NewGenres) ||
            NewPublishYear <= 0 || string.IsNullOrWhiteSpace(NewISBN) || NewQuantity <= 0)
            return;

        // Validate ISBN - only digits
        if (!NewISBN.All(char.IsDigit))
            return;

        var book = new Book { Id = Books.Count + 1, Title = NewTitle, PublishYear = NewPublishYear, ISBN = NewISBN, QuantityInStock = NewQuantity };

        // Parse authors
        var authorNames = NewAuthors.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var name in authorNames)
        {
            var parts = name.Split(' ', 2);
            if (parts.Length == 2)
            {
                var author = new Author { Id = Books.Count + book.Authors.Count + 1, FirstName = parts[0], LastName = parts[1], BirthDate = DateTime.Now, Country = "Неизвестно" };
                book.Authors.Add(author);
                author.Books.Add(book);
            }
        }

        // Parse genres
        var genreNames = NewGenres.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var name in genreNames)
        {
            var genre = new Genre { Id = Books.Count + book.Genres.Count + 1, Name = name, Description = "Добавлено пользователем" };
            book.Genres.Add(genre);
            genre.Books.Add(book);
        }

        Books.Add(book);
        FilterBooks();

        // Clear fields
        NewTitle = string.Empty;
        NewAuthors = string.Empty;
        NewGenres = string.Empty;
        NewPublishYear = 0;
        NewISBN = string.Empty;
        NewQuantity = 0;
        OnPropertyChanged(nameof(NewTitle));
        OnPropertyChanged(nameof(NewAuthors));
        OnPropertyChanged(nameof(NewGenres));
        OnPropertyChanged(nameof(NewPublishYear));
        OnPropertyChanged(nameof(NewISBN));
        OnPropertyChanged(nameof(NewQuantity));
    }
}
