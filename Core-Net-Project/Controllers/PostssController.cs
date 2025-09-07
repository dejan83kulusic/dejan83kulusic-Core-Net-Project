using Core_Net_Project.Model.DTOs;
using Core_Net_Project.Services;
using Microsoft.AspNetCore.Authorization;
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
    [AllowAnonymous]
    public async Task<IActionResult> GetPost(Guid id)
    {
        var post = await _service.GetPostByIdAsync(id);
        if (post == null) return NotFound();
        return Ok(post);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetPosts([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var posts = await _service.GetPostsAsync(page, pageSize);
        return Ok(posts);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> CreatePost([FromBody] CreatePostRequest request)
    {
        var post = await _service.CreatePostAsync(request.Title, request.Body);
        return CreatedAtAction(nameof(GetPost), new { id = post.Id }, post);
    }

    [HttpPut("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> UpdatePost(Guid id, [FromBody] UpdatePostRequest dto)
    {
        var updatedPost = await _service.UpdatePostAsync(id, dto.Title, dto.Body);

        if (updatedPost == null)
            return NotFound();

        return Ok(updatedPost);
    }

    [HttpDelete("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> DeletePost(Guid id)
    {
        var deleted = await _service.DeletePostAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
