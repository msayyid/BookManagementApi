namespace BookManagementApi.Models;

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = ""; // non-nullable
    
    // one author can have many books
    public List<Book> Books { get; set; } = new(); // collection navigation property
}