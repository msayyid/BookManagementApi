using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.CompilerServices;
using BookManagementApi.Data;
using BookManagementApi.Models;
namespace BookManagementApi.Services;

public class SupplierService
{
    private readonly AppDbContext _context;

    public SupplierService(AppDbContext context)
    {
        _context = context;
    }
    
    // create; ignore client-supplied IDs and nested books during creation
    public async Task<Supplier> CreateAsync(Supplier supplier)
    {
        // ignore any client-supplied books
        supplier.Books = new();
        
        supplier.Id = 0; // ignore client provided id, to generate them automatically
        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }
    
    
    // retrieve suppliers with their associated books
    public async Task<List<Supplier>> GetAllAsync()
    {
        return await _context.Suppliers
            .Include(s => s.Books)
            .ToListAsync();
    }
    
    
    // retrieve a supplier with their books by id
    public async Task<Supplier?> GetByIdAsync(int id)
    {
        return await _context.Suppliers
            .Include(s => s.Books)
            .FirstOrDefaultAsync(s => s.Id == id);
    }
    
    
    // update only the supplier's name and email
    public async Task<Supplier?> UpdateAsync(int id, Supplier updatedSupplier)
    {
        var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id);
        if (supplier is null)
        {
            return null;
        }
        
        // update only the supplier's own properties
        // Book associations are managed through separate endpoints. 
        supplier.Name = updatedSupplier.Name;
        supplier.Email = updatedSupplier.Email;
         
        await _context.SaveChangesAsync();
        return supplier;
    }
    
    
    // delete a supplier
    public async Task<bool> DeleteAsync(int id)
    {
        var result = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id);
        if (result is null)
        {
            return false;
        }
        
        // Delete the supplier from the suppliers table.
        // Database cascade deletion automatically removes
        // its associations from the bookSupplier junction table.
        // The associated books themselves are preserved. 
        _context.Suppliers.Remove(result);
        await _context.SaveChangesAsync();
        return true; 
    }
    
}