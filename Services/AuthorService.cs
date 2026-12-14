using Microsoft.EntityFrameworkCore;
using BookManagementApi.Data;
using BookManagementApi.Models;

namespace BookManagementApi.Services;

public class AuthorService
{
    private readonly AppDbContext _context;

    public AuthorService(AppDbContext context)
    {
        _context = context;
    }
    
    // create
    public async Task<Author> CreateAsync(Author author)
    {
        // ignore any client supplied books
        author.Books = new();
        
        // let the db generate the author's id
        // we were not doing this before????
        author.Id = 0;
        
        
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return author;
    }
    
    // get all with books
    public async Task<List<Author>> GetAllAsync()
    {
        return await _context.Authors
            .Include(a => a.Books)
            .ToListAsync();
    }
    
    // get by id; retrieve an author with their books
    public async Task<Author?> GetByIdAsync(int id)
    {
        return await _context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);
    }
    
    
    // update
    public async Task<Author?> UpdateAsync(int id, Author updatedAuthor)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(a => a.Id == id);
        if (author is null)
        {
            return null;
        }

        author.Name = updatedAuthor.Name;
        // what about books? i mean do we not need to change the books?
        // i mean i m not sure
        await _context.SaveChangesAsync();
        return author;
    }
    
    // delete
    public async Task<bool> DeleteAsync(int id)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(a => a.Id == id);
        if (author is null)
        {
            return false;
        }

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return true;
    }
}