using HexagonalExample2.Application.DtoClasses.BookTags;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HexagonalExample2.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookTagController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BookTagController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllBookTagsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetBookTagByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookTagRequest request)
        {
            var command = new CreateBookTagCommand
            {
                BookId = request.BookId,
                TagId = request.TagId
            };

            await _mediator.Send(command);
            return Ok("BookTag created");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBookTagRequest request)
        {
            var command = new UpdateBookTagCommand
            {
                Id = id,
                BookId = request.BookId,
                TagId = request.TagId
            };

            await _mediator.Send(command);
            return Ok("BookTag updated");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteBookTagCommand { Id = id };
            await _mediator.Send(command);
            return Ok("BookTag deleted");
        }

        public record CreateBookTagRequest(int BookId, int TagId);
        public record UpdateBookTagRequest(int BookId, int TagId);
    }
}

