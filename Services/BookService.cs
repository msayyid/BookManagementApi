using Microsoft.EntityFrameworkCore;
using BookManagementApi.Data;
using BookManagementApi.Enums;
using BookManagementApi.Models;

namespace BookManagementApi.Services;

public class BookService
{
    private readonly AppDbContext _context; // field for the AppDbContext

    public BookService(AppDbContext context)
    {
        _context = context; // receive the context via DI
    }
    
    // create a book
    // public async Task<Book> CreateAsync(Book newBook)
    // {
    //     // basic request input validation is handled by the controller
    //     // business rules and database-related validation
    //     // are handled by the service
    //     _context.Books.Add(newBook);
    //     await _context.SaveChangesAsync();
    //     return newBook;
    //
    // }
    
    // new create a book
    public async Task<Book?> CreateAsync(Book newBook)
    {

        var authorExists = await _context.Authors.AnyAsync(a => a.Id == newBook.AuthorId);
        if (!authorExists)
        {
            return null;
        }
        
        // make sure authorDetails is null
        newBook.AuthorDetails = null;
        
        // prevent creating suppliers in here
        newBook.Suppliers = new();
        
        // ignore any client-supplied book id
        newBook.Id = 0;
        
        // add the new book
        _context.Books.Add(newBook);
        await _context.SaveChangesAsync();
        
        // this is called explicit loading, whereas Include() is called eager loading
        // Explicitly load related data for an existing tracked entity
        // after this, the response will contain the author details as well
        await _context.Entry(newBook)
            .Reference(b => b.AuthorDetails)
            .LoadAsync();
        return newBook;
    }
    
    // retrieve all books with author details and their suppliers
    public async Task<List<Book>> GetAllAsync()
    {
        return await _context.Books
            .Include(b => b.AuthorDetails)
            .Include(b => b.Suppliers)
            .ToListAsync();
    }
    
    // retrieve a book by id with author details
    public async Task<Book?> GetByIdAsync(int id)
    {
        var book = await _context.Books
            .Include(b => b.AuthorDetails)
            .Include(b => b.Suppliers)
            .FirstOrDefaultAsync(b => b.Id == id);
        return book;
    }
    
    
    // retrieve available books with author details
    public async Task<List<Book>> GetAvailableAsync()
    {
        return await _context.Books
            .Include(b => b.AuthorDetails)
            .Include(b => b.Suppliers)
            .Where(b => b.IsAvailable).ToListAsync();
    }
    
    
    // // retrieve books by author
    // public async Task<List<Book>> GetByAuthorAsync(string author)
    // {
    //     return await _context.Books.Where(b => b.Author == author).ToListAsync();
    // }
    
    
    // author filtering by author name
    public async Task<List<Book>> GetByAuthorNameAsync(string name)
    {
        return await _context.Books
            .Include(b => b.AuthorDetails)
            .Include(b => b.Suppliers)
            .Where(b => b.AuthorDetails!.Name == name) // i am getting a warning for null reference in here
            .ToListAsync();
    }
    
    // author filtering by id
    public async Task<List<Book>> GetByAuthorIdAsync(int id)
    {
        return await _context.Books
            .Include(b => b.AuthorDetails)
            .Include(b => b.Suppliers)
            .Where(b => b.AuthorId == id) // null reference warning fixed with "!"
            .ToListAsync();
    }
    
    
    // update a book
    public async Task<(Book? Book, bool InvalidAuthor)> UpdateAsync(int id, Book updatedBook)
    // there are three possible outcomes:
    // book - null; invalidAuthor - false
    // book - null; invalidAuthor - true
    // book - exists; invalidAuthor - false;
    {
        // check book exists
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book is null)
        {
            return (null, false);
        }
        
        // check author exists
        var authorExists = await _context.Authors.AnyAsync(a => a.Id == updatedBook.AuthorId);
        // author doesn't exist
        if (!authorExists)
        {
            // author doesn't
            return (null, true);
        }
        
        // book exists and author exists (book, false) is below
        
        
        book.IsAvailable = updatedBook.IsAvailable;
        book.Name = updatedBook.Name;
        book.Price = updatedBook.Price;
        book.AuthorId = updatedBook.AuthorId;
        await _context.SaveChangesAsync();
        
        // Explicitly load the related author. 
        await _context.Entry(book)
            .Reference(b => b.AuthorDetails)
            .LoadAsync();
        
        // Explicitly load the related suppliers. 
        await _context.Entry(book)
            .Collection(b => b.Suppliers)
            .LoadAsync();
        return (book, false);
    } 
    
    
    // delete a book
    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book is null)
        {
            return false;
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }
    
    
    // assign a supplier to a book
    public async Task<SupplierAssignmentResult> AddSupplierToBookAsync(int bookId, int supplierId)
    {
        Book? book = await _context.Books
            .Include(b => b.Suppliers)
            .FirstOrDefaultAsync(b => b.Id == bookId);
        if (book is null)
        {
            return SupplierAssignmentResult.BookNotFound;
        }

        Supplier? supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Id == supplierId);
        if (supplier is null)
        {
            return SupplierAssignmentResult.SupplierNotFound;
        }
        
        // check if not already assigned
        if (book.Suppliers.Any(s => s.Id == supplierId))
        {
            // checks whether the supplier is already associated with the book
            return SupplierAssignmentResult.AlreadyAssigned;
        }

        book.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();
        return SupplierAssignmentResult.Success;

    }
    
    
    // remove a supplier from a book
    public async Task<SupplierRemovalResult> RemoveSupplierFromBookAsync(int bookId, int supplierId)
    {
        var book = await _context.Books
            .Include(b => b.Suppliers)
            .FirstOrDefaultAsync(b => b.Id == bookId);
        if (book is null)
        {
            return SupplierRemovalResult.BookNotFound;
        }

        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Id == supplierId);
        if (supplier is null)
        {
            return SupplierRemovalResult.SupplierNotFound;
        }
        
        // relationship doesn't exist
        var relationshipExists = book.Suppliers.Any(s => s.Id == supplierId);
        if (!relationshipExists)
        {
            return SupplierRemovalResult.RelationshipNotFound;
        }
        
        // remove only the relationship, not the supplier itself
        // EF Core deletes the corresponding junction table record. 
        book.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();
        
        return SupplierRemovalResult.Success;
        
    }
    
    
    
    
    



}