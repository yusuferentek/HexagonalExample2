using HexagonalExample2.Application.DtoClasses.Authors;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.AuthorUseCases
{
    public class UpdateAuthorHandler : IRequestHandler<UpdateAuthorCommand, Unit>
    {
        private readonly IAuthorRepository _repository;

        public UpdateAuthorHandler(IAuthorRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateAuthorCommand request, CancellationToken cancellationToken)
        {
            var author = await _repository.GetByIdAsync(request.Id);
            if (author == null)
                throw new Exception($"Author with id {request.Id} not found");

            author.Name = request.Name;
            author.Surname = request.Surname;

            await _repository.UpdateAsync(author);
            return Unit.Value;
        }
    }
}

