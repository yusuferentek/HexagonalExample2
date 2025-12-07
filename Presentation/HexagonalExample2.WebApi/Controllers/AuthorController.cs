using HexagonalExample2.Application.DtoClasses.Authors;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HexagonalExample2.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthorController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllAuthorsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetAuthorByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAuthorRequest request)
        {
            var command = new CreateAuthorCommand
            {
                Name = request.Name,
                Surname = request.Surname
            };

            await _mediator.Send(command);
            return Ok("Author created");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAuthorRequest request)
        {
            var command = new UpdateAuthorCommand
            {
                Id = id,
                Name = request.Name,
                Surname = request.Surname
            };

            await _mediator.Send(command);
            return Ok("Author updated");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteAuthorCommand { Id = id };
            await _mediator.Send(command);
            return Ok("Author deleted");
        }

        public record CreateAuthorRequest(string Name, string Surname);
        public record UpdateAuthorRequest(string Name, string Surname);
    }
}

