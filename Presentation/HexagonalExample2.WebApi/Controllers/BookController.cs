using HexagonalExample2.Application.DtoClasses.Books;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HexagonalExample2.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BookController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllBooksQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetBookByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookRequest request)
        {
            var command = new CreateBookCommand
            {
                Title = request.Title,
                AuthorId = request.AuthorId,
                CategoryId = request.CategoryId
            };

            await _mediator.Send(command);
            return Ok("Book created");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBookRequest request)
        {
            var command = new UpdateBookCommand
            {
                Id = id,
                Title = request.Title,
                AuthorId = request.AuthorId,
                CategoryId = request.CategoryId
            };

            await _mediator.Send(command);
            return Ok("Book updated");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteBookCommand { Id = id };
            await _mediator.Send(command);
            return Ok("Book deleted");
        }

        public record CreateBookRequest(string Title, int AuthorId, int? CategoryId);
        public record UpdateBookRequest(string Title, int AuthorId, int? CategoryId);
    }
}

