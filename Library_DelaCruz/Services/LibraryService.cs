using Library_DelaCruz.Models;
namespace Library_DelaCruz.Services;
    public static class LibraryService
{
    public static List<Book> Books { get; } = new List<Book>();
    public static List<Author> Authors { get; } = new List<Author>();

    static LibraryService()
    {

        var author1 = new Author { Id = 1, Name = "J.R.R. Tolkien" };
        var author2 = new Author { Id = 2, Name = "H.K. Rowling" };
        var author3 = new Author { Id = 3, Name = "J.R.R. Abante" };
        var author4 = new Author { Id = 4, Name = "J.R.R. Mustafa" };
        var author5 = new Author { Id = 5, Name = "Hulk Hogan" };
        var author6 = new Author { Id = 6, Name = "Ozzy Osbourne" };
        Authors.AddRange(new[] { author1, author2, author3, author4, author5, author6 });

        Books.AddRange(new[]
        {
                new Book { Id = 1, Title = "LOTR", Genre = "Kids", IsAvailable = true, AuthorId = author1.Id, Author = author1 },
                new Book { Id = 2, Title = "Harry Puto", Genre = "Scifi", IsAvailable = true, AuthorId = author2.Id, Author = author2 },
                new Book { Id = 3, Title = "DDS. Anthology", Genre = "Kids", IsAvailable = true, AuthorId = author3.Id, Author = author3 },
                new Book { Id = 4, Title = "Iron Man", Genre = "Horror", IsAvailable = true, AuthorId = author4.Id, Author = author4 },
                new Book { Id = 5, Title = "Marvelous", Genre = "Educational", IsAvailable = true, AuthorId = author5.Id, Author = author5 },
                new Book { Id = 6, Title = "Prince of Darkness", Genre = "Kids", IsAvailable = true, AuthorId = author6.Id, Author = author6 }
            });
    }

    public static List<Book> GetAllBooks()
    {
        return Books;
    }
}
