namespace BookManagementApi.Data;
using Microsoft.EntityFrameworkCore;
using BookManagementApi.Models;


public class AppDbContext : DbContext
{
    // receive db configuration from DI
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) // pass options ot the parent DbContext
    {
        
    }

    public DbSet<Book> Books { get; set; } = null!;  // this basically gives as access to use Books table

    
    // access point to the Authors table
    public DbSet<Author> Authors { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // explicitly map the Book entity to the existing table
        // prevent unnecessary table renaming during migration
        modelBuilder.Entity<Book>().ToTable("books");
    }
    
    // Access point for querying and modifying suppliers 
    public DbSet<Supplier> Suppliers { get; set; } = null!; 
    
    // EF Core discovers the many-to-many relationship through the collection navigation properties
    // in `Book` and `Supplier`. It automatically creates a junction table containing
    // the foreign keys and a composite primary key. 
}