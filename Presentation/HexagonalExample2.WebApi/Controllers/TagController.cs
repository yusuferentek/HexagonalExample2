using HexagonalExample2.Application.DtoClasses.Tags;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HexagonalExample2.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TagController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TagController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllTagsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetTagByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTagRequest request)
        {
            var command = new CreateTagCommand
            {
                Name = request.Name
            };

            await _mediator.Send(command);
            return Ok("Tag created");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTagRequest request)
        {
            var command = new UpdateTagCommand
            {
                Id = id,
                Name = request.Name
            };

            await _mediator.Send(command);
            return Ok("Tag updated");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteTagCommand { Id = id };
            await _mediator.Send(command);
            return Ok("Tag deleted");
        }

        public record CreateTagRequest(string Name);
        public record UpdateTagRequest(string Name);
    }
}

