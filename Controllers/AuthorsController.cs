using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Diagnostics;
using BookManagementApi.Services;
using BookManagementApi.Models;

namespace BookManagementApi.Controllers;


[ApiController]
[Route("authors")]
public class AuthorsController : ControllerBase
{
    private readonly AuthorService _service;

    public AuthorsController(AuthorService service)
    {
        _service = service;
    }
    
    // create a new author
    [HttpPost]
    public async Task<IActionResult> Create(Author newAuthor)
    {
        if (string.IsNullOrWhiteSpace(newAuthor.Name))
        {
            return BadRequest("Author is empty");
        }
        
        var createdAuthor = await _service.CreateAsync(newAuthor);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdAuthor.Id },
            createdAuthor);
    }
    
    // get all
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var authors = await _service.GetAllAsync();
        return Ok(authors);
    }
    
    // get by id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var author = await _service.GetByIdAsync(id);
        if (author is null)
        {
            return NotFound();
            
        }

        return Ok(author);
    }
    
    // update PUT
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Author updatedAuthor)
    {
        if (string.IsNullOrWhiteSpace(updatedAuthor.Name))
        {
            return BadRequest("Name is empty");
        }

        var result = await _service.UpdateAsync(id, updatedAuthor);
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }
    
    
    // delete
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