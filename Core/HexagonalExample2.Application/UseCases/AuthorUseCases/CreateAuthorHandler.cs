using HexagonalExample2.Application.DtoClasses.Authors;
using HexagonalExample2.Domain.Entities;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.AuthorUseCases
{
    public class CreateAuthorHandler : IRequestHandler<CreateAuthorCommand, Unit>
    {
        private readonly IAuthorRepository _repository;

        public CreateAuthorHandler(IAuthorRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(CreateAuthorCommand request, CancellationToken cancellationToken)
        {
            Author author = new Author()
            {
                Name = request.Name,
                Surname = request.Surname,
                CreatedDate = DateTime.Now
            };
           
            await _repository.CreateAsync(author);
            return Unit.Value;
        }
    }
}

