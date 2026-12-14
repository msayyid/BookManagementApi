namespace BookManagementApi.Models;

public class Book
{
    public int Id { get; set; } // PK, automatically assigned
    public string Name { get; set; } = ""; // non-nullable 
    // public string Author { get; set; } = "";
    public decimal Price { get; set; } // non-nullable by default, default is 0
    public bool IsAvailable { get; set; } // default is false
    
    // one book can belong to one author
    // fk referencing the Authors table
    // temporarily nullable so existing books can be preserved
    // while we migrate and populate the author information
    public int AuthorId { get; set; } 
    
    // Reference navigation property representing the related author,
    // nullable because an author may not have been assigned or loaded.
    // We don't use new() because we don't want to create a new author. 
    public Author? AuthorDetails { get; set; }
    
    
    // A book can be supplied by many suppliers
    // collection navigation property 
    // Together with `Supplier.Books` this allows EF Core
    // to discover the many-to-many relationship automatically. 
    public List<Supplier> Suppliers { get; set; } = new();
}