namespace BookManagementApi.Models;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = ""; // non-nullable
    
    // a supplier can have many books to supply
    // collection navigation property
    // Initialize an empty list to avoid null reference errors. 
    public List<Book> Books { get; set; } = new();
    
}