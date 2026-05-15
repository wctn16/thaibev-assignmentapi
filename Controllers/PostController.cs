using AuthApi.Data;
using PostApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace PostApi.Controllers;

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
        try
        {
            var data = await _db.Posts
                .Include(p => p.Comments)
                .Select(p => new
                {
                    p.Id,
                    p.Username,
                    p.ImageUrl,
                    p.CreatedAt,
                    Comments = p.Comments.Select(c => new
                    {
                        c.Id,
                        c.Username,
                        c.TextComment,
                        c.CreatedAt
                    })
                })
                .ToListAsync();
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "เกิดข้อผิดพลาดในการดึงข้อมูล", error = ex.Message });
        }
    }

    [AllowAnonymous]
    [HttpPost("CreatePost")]
    public async Task<IActionResult> CreatePost([FromBody] Post req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.ImageUrl))
            return BadRequest(new { message = "กรุณากรอกข้อมูลให้ครบถ้วน" });

        var post = new Post
        {
            Username = req.Username,
            ImageUrl = req.ImageUrl
        };

        _db.Posts.Add(post);
        await _db.SaveChangesAsync();
        return Ok(post);
    }

    [HttpPost("AddComment")]
    public async Task<IActionResult> AddComment([FromBody] Comment req)
    {
        try
        {
            if (string.IsNullOrEmpty(req.Username) || string.IsNullOrEmpty(req.TextComment))
                return BadRequest(new { message = "กรุณากรอกข้อมูลให้ครบถ้วน" });
            var postData = await _db.Posts.FindAsync(req.PostId);
            if (postData == null)
            {
                return NotFound(new { message = "ไม่พบโพสต์ที่ระบุ" });
            }
            else
            {
                var comment = new Comment
                {
                    PostId = req.PostId,
                    Username = req.Username,
                    TextComment = req.TextComment
                };
                _db.Comments.Add(comment);
                await _db.SaveChangesAsync();
                return Ok(comment);
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "เกิดข้อผิดพลาดในการเพิ่มคอมเมนต์", error = ex.Message });
        }
    }
}