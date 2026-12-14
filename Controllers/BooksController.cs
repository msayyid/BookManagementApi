using Microsoft.AspNetCore.Mvc;
using BookManagementApi.Enums;
using BookManagementApi.Models;
using BookManagementApi.Services;

namespace BookManagementApi.Controllers;


[ApiController] // enables API-specific behaviors, such as automatic model validation, and binding-source inference
[Route("books")]
public class BooksController : ControllerBase
// ControllerBase provies methods such as Ok(), NotFound()...
{
    private readonly BookService _service;

    public BooksController(BookService service)
    {
        _service = service;
    } 
    
    
    // create a book
    [HttpPost]
    public async Task<IActionResult> Create(Book newBook)
    {
        // if (string.IsNullOrWhiteSpace(newBook.Author))
        // {
        //     return BadRequest("Author cannot be empty");
        // }

        if (string.IsNullOrWhiteSpace(newBook.Name))
        {
            return BadRequest("Name cannot be empty");
        }

        if (newBook.Price < 0)
        {
            return BadRequest("Price cannot be negative");
        }
        

        var createdBook = await _service.CreateAsync(newBook);
        if (createdBook is null)
        {
            return BadRequest("Author doesn't exist");
        }
        return CreatedAtAction(
            nameof(GetById), // method that retrieves it
            new { id = createdBook.Id }, // parameter for the method to retrieve
            createdBook); // the created object itself
    }
    
    
    // retrieve all books
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var books = await _service.GetAllAsync();
        return Ok(books);
    }
    
    // retrieve a book by ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _service.GetByIdAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        return Ok(book);
    }
    
    
    // retrieve available books
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailable()
    {
        var availableBooks = await _service.GetAvailableAsync();
        return Ok(availableBooks);
    }
    
    
    // // retrieve books by author using a query parameter
    // [HttpGet("by-author")]
    // public async Task<IActionResult> GetByAuthor([FromQuery] string? author)
    // {
    //     // validate the supplied search parameter
    //     if (string.IsNullOrWhiteSpace(author))
    //     {
    //         return BadRequest("Author cannot be empty");
    //     }
    //     
    //     var booksByAuthor = await _service.GetByAuthorAsync(author);
    //     
    //     return Ok(booksByAuthor);
    //
    // }
    // new retrieve books by author name
    [HttpGet("by-author")]
    public async Task<IActionResult> GetByAuthorName([FromQuery] string? authorName)
    {
        if (string.IsNullOrWhiteSpace(authorName))
        {
            return BadRequest("Author name is empty");
        }

        var booksByAuthorName = await _service.GetByAuthorNameAsync(authorName);
        return Ok(booksByAuthorName);
    } 
    
    
    // get by author id endpoint
    [HttpGet("by-author-id/{authorId}")] 
    public async Task<IActionResult> GetByAuthorId(int authorId)
    {
        var books = await _service.GetByAuthorIdAsync(authorId);
        return Ok(books);
    }
    
    // update a book
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Book updatedBook)
    {
        // if (string.IsNullOrWhiteSpace(updatedBook.Author))
        // {
        //     return BadRequest("Author cannot be empty");
        // }

        if (string.IsNullOrWhiteSpace(updatedBook.Name))
        {
            return BadRequest("Name cannot be empty");
        }

        if (updatedBook.Price < 0)
        {
            return BadRequest("Price cannot be negative");
        }

        var (book, invalidAuthor) = await _service.UpdateAsync(id, updatedBook);
        
        
        // if the supplied author does not exist
        if (invalidAuthor)
        {
            return BadRequest("Invalid author id");
        }
        
        // if book doesn't exist
        if (book is null && !invalidAuthor) //
        {
            return NotFound("Book not found");
        }

        return Ok(book);
    }
    
    
    // delete a book 
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
    
    
    // assign a supplier
    [HttpPost("{bookId}/suppliers/{supplierId}")]
    public async Task<IActionResult> AddSupplierToBook(int bookId, int supplierId)
    {
        var result = await _service.AddSupplierToBookAsync(bookId, supplierId);
        if (result is SupplierAssignmentResult.BookNotFound)
        {
            return NotFound("Book Not Found");
        }

        if (result is SupplierAssignmentResult.SupplierNotFound)
        {
            return NotFound("SupplierAssignmentResult.SupplierNotFound");

        }

        if (result is SupplierAssignmentResult.AlreadyAssigned)
        {
            return Conflict("SupplierAssignmentResult.AlreadyAssigned");
        }

        return NoContent();
    }
    
    
    // remove a supplier association
    [HttpDelete("{bookId}/suppliers/{supplierId}")]
    public async Task<IActionResult> RemoveSupplierFromBook(int bookId, int supplierId)
    {
        var result = await _service.RemoveSupplierFromBookAsync(bookId, supplierId);

        return result switch
        {
            SupplierRemovalResult.BookNotFound => NotFound("Book not found"),
            SupplierRemovalResult.RelationshipNotFound => NotFound("Supplier is not assigned to this book"),
            SupplierRemovalResult.SupplierNotFound => NotFound("Supplier not found"),
            SupplierRemovalResult.Success => NoContent(),
            _ => StatusCode(500)
            
        };

        // if (result is SupplierRemovalResult.BookNotFound)
        // {
        //     return NotFound(SupplierRemovalResult.BookNotFound);
        // }
        //
        // if (result is SupplierRemovalResult.RelationshipNotFound)
        // {
        //     return NotFound(SupplierRemovalResult.RelationshipNotFound);
        // }
        //
        // if (result is SupplierRemovalResult.SupplierNotFound)
        // {
        //     return NotFound(SupplierRemovalResult.SupplierNotFound);
        // }
        //
        // return NoContent();
    }
    
}