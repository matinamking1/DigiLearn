using Blog.Api.Requests.Posts;
using Blog.Api.Responses.Common;
using Blog.Api.Responses.Posts;
using Blog.Api.Services.Admin.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Blog.Api.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/posts")]
    [Produces("application/json")]
    public sealed class PostsController(
    IPostService postService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(
        typeof(PagedResponse<IndexPostResponse>),
        StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<IndexPostResponse>>> Index(
        [FromQuery] IndexPostRequest request,
        CancellationToken cancellationToken)
        {
            var response = await postService.IndexAsync(
                request,
                cancellationToken);

            return Ok(response);
        }

        [HttpGet("{id:guid}", Name = nameof(GetById))]
        [ProducesResponseType(
            typeof(ShowPostResponse),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ShowPostResponse>> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var response = await postService.GetByIdAsync(
                id,
                cancellationToken);

            return Ok(response);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(
            typeof(CreatePostResponse),
            StatusCodes.Status201Created)]
        public async Task<ActionResult<CreatePostResponse>> Create(
            [FromForm] CreatePostRequest request,
            CancellationToken cancellationToken)
        {
            var authorIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(authorIdValue, out var authorId))
                return Unauthorized();

            var response = await postService.CreateAsync(
                request,
                authorId,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = response.Id },
                response);
        }

        [HttpPut("{id:guid}")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            Guid id,
            [FromForm] UpdatePostRequest request,
            CancellationToken cancellationToken)
        {
            await postService.UpdateAsync(
                id,
                request,
                cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            await postService.DeleteAsync(
                id,
                cancellationToken);

            return NoContent();
        }

        [HttpPost("{id:guid}/publish")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Publish(
            Guid id,
            CancellationToken cancellationToken)
        {
            await postService.PublishAsync(
                id,
                cancellationToken);

            return NoContent();
        }

        [HttpPost("{id:guid}/archive")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Archive(
            Guid id,
            CancellationToken cancellationToken)
        {
            await postService.ArchiveAsync(
                id,
                cancellationToken);

            return NoContent();
        }
    }
}
