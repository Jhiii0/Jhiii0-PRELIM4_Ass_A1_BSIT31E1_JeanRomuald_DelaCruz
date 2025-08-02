namespace Library_DelaCruz.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string? Title { get; set; } 
        public string? ISBN { get; set; } 
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        public string? Genre { get; set; } 
        public bool IsAvailable { get; set; }
    }
}