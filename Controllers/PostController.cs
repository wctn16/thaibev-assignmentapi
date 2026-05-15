using AuthApi.Data;
using AuthApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Controllers;

[ApiController]
[Route("api/posts")]
public class PostController : ControllerBase
{
    private readonly AppDbContext _db;

    public PostController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("GetContentData")]
    public async Task<IActionResult> GetContentData()
    {
        var posts = await _db.Posts
            .Include(p => p.Comments)
            .ToListAsync();
        return Ok(posts);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPost(int id)
    {
        var post = await _db.Posts
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null) return NotFound();
        return Ok(post);
    }
    [AllowAnonymous]
    [HttpPost("CreatePost")]
    public async Task<IActionResult> CreatePost([FromBody] CreatePostRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.ImageUrl))
            return BadRequest(new { message = "กรุณากรอกข้อมูลให้ครบถ้วน" });

        var post = new Post
        {
            Username = req.Username,
            ImageUrl = req.ImageUrl
        };

        _db.Posts.Update(post);
        await _db.SaveChangesAsync();
        return Ok(post);
    }

    [HttpPost("{id}/comments")]
    public async Task<IActionResult> AddComment(int id, [FromBody] AddCommentRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Content))
            return BadRequest(new { message = "กรุณากรอกข้อมูลให้ครบถ้วน" });

        var post = await _db.Posts.FindAsync(id);
        if (post == null) return NotFound();

        var comment = new Comment
        {
            PostId = id,
            Username = req.Username,
            Content = req.Content
        };

        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();
        return Ok(comment);
    }
}

public record AddCommentRequest(string Username, string Content);
public record CreatePostRequest(int Id, string Username, string ImageUrl, DateTime CreatedAt);
