using HexagonalExample2.Application.DtoClasses.Tags;
using HexagonalExample2.Domain.Entities;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.TagUseCases
{
    public class CreateTagHandler : IRequestHandler<CreateTagCommand, Unit>
    {
        private readonly ITagRepository _repository;

        public CreateTagHandler(ITagRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(CreateTagCommand request, CancellationToken cancellationToken)
        {
            Tag tag = new Tag()
            {
                Name = request.Name,
                CreatedDate = DateTime.Now
            };
           
            await _repository.CreateAsync(tag);
            return Unit.Value;
        }
    }
}

