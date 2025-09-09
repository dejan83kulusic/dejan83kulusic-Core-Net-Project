using Core_Net_Project.Model.DTOs;
using Core_Net_Project.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly ICoreNetServices _service;

    public PostsController(ICoreNetServices service)
    {
        _service = service;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPost(Guid id)
    {
        try
        {
            var post = await _service.GetPostByIdAsync(id);
            if (post == null) return NotFound();
            return Ok(post);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetPosts([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        try
        {
            var posts = await _service.GetPostsAsync(page, pageSize);
            return Ok(posts);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreatePost([FromBody] CreatePostRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Body))
                return BadRequest("Title and Body are required.");

            var post = await _service.CreatePostAsync(request.Title, request.Body);
            if (post == null) return StatusCode(500, "Failed to create post.");

            _service.InvalidateCache(post.Id);

            return CreatedAtAction(nameof(GetPost), new { id = post.Id }, post);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePost(Guid id, [FromBody] UpdatePostRequest dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Body))
                return BadRequest("Title and Body are required.");

            var updatedPost = await _service.UpdatePostAsync(id, dto.Title, dto.Body);
            if (updatedPost == null) return NotFound();

            _service.InvalidateCache(id);

            return Ok(updatedPost);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePost(Guid id)
    {
        try
        {
            var deleted = await _service.DeletePostAsync(id);
            if (!deleted) return NotFound();

            _service.InvalidateCache(id);

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
        }
    }
}
