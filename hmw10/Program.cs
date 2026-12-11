using System;

public delegate int BookComparison(Book a, Book b);   // <-- ДОБАВИТЬ

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Publisher { get; set; }

    public Book(string title, string author, string publisher)
    {
        Title = title;
        Author = author;
        Publisher = publisher;
    }

    public override string ToString() =>
        $"{Title} by {Author}, published by {Publisher}";
}

public class BookCollection
{
    private Book[] _books;

    public BookCollection(Book[] books)
    {
        _books = books ?? Array.Empty<Book>();
    }

    public int Count => _books.Length;
    public Book this[int i] => _books[i];

    public void Sort(BookComparison compare)
    {
        if (compare == null)
            throw new ArgumentNullException(nameof(compare));

        for (int i = 1; i < _books.Length; i++)
        {
            Book key = _books[i];
            int j = i - 1;
            while (j >= 0 && compare(_books[j], key) > 0)
            {
                _books[j + 1] = _books[j];
                j--;
            }
            _books[j + 1] = key;
        }
    }

    public void Print()
    {
        foreach (var b in _books)
            Console.WriteLine(b);
    }
}

class Program
{
    static void Main()
    {
        var books = new Book[]
        {
            new Book("Война и мир", "Толстой", "Эксмо"),
            new Book("Преступление и наказание", "Достоевский", "АСТ"),
            new Book("Мастер и Маргарита", "Булгаков", "Азбука"),
        };

        var collection = new BookCollection(books);

      
        collection.Sort((a, b) => string.Compare(a.Title, b.Title, StringComparison.Ordinal));
        Console.WriteLine("== По названию ==");
        collection.Print();

        
        collection.Sort((a, b) => string.Compare(a.Author, b.Author, StringComparison.Ordinal));
        Console.WriteLine("\n== По автору ==");
        collection.Print();

      
        collection.Sort((a, b) => string.Compare(a.Publisher, b.Publisher, StringComparison.Ordinal));
        Console.WriteLine("\n== По издательству ==");
        collection.Print();
    }
}