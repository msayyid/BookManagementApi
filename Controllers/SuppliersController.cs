using Microsoft.AspNetCore.Mvc;
using BookManagementApi.Services;
using BookManagementApi.Models;

namespace BookManagementApi.Controllers;

[ApiController]
[Route("suppliers")]
public class SuppliersController : ControllerBase
{
    private readonly SupplierService _service;
    
    public SuppliersController(SupplierService service)
    {
        _service = service;
    }
    
    // create
    [HttpPost]
    public async Task<IActionResult> Create(Supplier newSupplier)
    {
        if (string.IsNullOrWhiteSpace(newSupplier.Name))
        {
            return BadRequest("Name is empty");
        }

        if (string.IsNullOrWhiteSpace(newSupplier.Email))
        {
            return BadRequest("Email is empty");
        }

        var createdSupplier = await _service.CreateAsync(newSupplier);
        return CreatedAtAction(
            nameof(GetById),
            new { id = createdSupplier.Id },
            createdSupplier);
    }
    
    
    // get all
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var suppliers = await _service.GetAllAsync();
        return Ok(suppliers);
    }
    
    
    // get by id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var supplier = await _service.GetByIdAsync(id);
        if (supplier is null)
        {
            return NotFound();
        }

        return Ok(supplier);
    }
    
    // update 
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Supplier updatedSupplier)
    {
        if (string.IsNullOrWhiteSpace(updatedSupplier.Name))
        {
            return BadRequest("Name is empty");
        }

        if (string.IsNullOrWhiteSpace(updatedSupplier.Email))
        {
            return BadRequest("Email is empty");
        }

        var supplier = await _service.UpdateAsync(id, updatedSupplier);
        if (supplier is null)
        {
            return NotFound();
        }

        return Ok(supplier);
    }
    
    
    // Delete 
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
}