using CmsApp.ContentService.Services;
using CmsApp.Shared.DTOs.Contents;
using CmsApp.Shared.DTOs.Users;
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
    public async Task<IActionResult> GetAll([FromServices] UserHttpClient userHttp)
    {
        var contents = await _context.Contents.ToListAsync();

        var result = new List<object>();

        foreach (var content in contents)
        {
            var user = await userHttp.GetUserByIdAsync(content.UserId);

            result.Add(new
            {
                content.Id,
                content.Title,
                content.Body,
                content.CreatedAt,
                content.UpdatedAt,
                content.UserId,
                UserFullName = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown"
            });
        }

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
            CreatedAt = DateTime.UtcNow,
            UserId = request.UserId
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
        content.UserId = request.UserId; 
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

    [HttpGet("with-user/{userId}")]
    public async Task<IActionResult> GetUserContentsWithOwner(Guid userId, [FromServices] UserHttpClient userHttp)
    {
        var user = await userHttp.GetUserByIdAsync(userId);
        if (user == null)
            return NotFound("User not found");

        var contents = _context.Contents
            .Where(c => c.UserId == userId)
            .Select(c => new
            {
                ContentId = c.Id,
                Title = c.Title,
                Body = c.Body,
                CreatedAt = c.CreatedAt,
                UserFullName = $"{user.FirstName} {user.LastName}"
            }).ToList();

        return Ok(contents);
    }
}
