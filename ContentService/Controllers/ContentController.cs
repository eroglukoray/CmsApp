using CmsApp.Shared.DTOs.Contents;
using ContentService.Data;
using ContentService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CmsApp.ContentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContentController : ControllerBase
{
    private readonly AppDbContext _context;

    public ContentController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var contents = await _context.Contents.ToListAsync();

        var result = contents.Select(c => new ContentDto
        {
            Id = c.Id,
            Title = c.Title,
            Body = c.Body,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var content = await _context.Contents.FindAsync(id);
        if (content == null)
            return NotFound();

        var dto = new ContentDto
        {
            Id = content.Id,
            Title = content.Title,
            Body = content.Body,
            CreatedAt = content.CreatedAt,
            UpdatedAt = content.UpdatedAt
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContentRequest request)
    {
        var content = new Content
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Body = request.Body,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Contents.AddAsync(content);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = content.Id }, content.Id);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateContentRequest request)
    {
        var content = await _context.Contents.FindAsync(id);
        if (content == null)
            return NotFound();

        content.Title = request.Title;
        content.Body = request.Body;
        content.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var content = await _context.Contents.FindAsync(id);
        if (content == null)
            return NotFound();

        _context.Contents.Remove(content);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
