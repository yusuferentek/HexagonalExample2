using HexagonalExample2.Application.DtoClasses.Authors;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.AuthorUseCases
{
    public class GetAuthorByIdHandler : IRequestHandler<GetAuthorByIdQuery, GetAuthorByIdQueryResult>
    {
        private readonly IAuthorRepository _repository;

        public GetAuthorByIdHandler(IAuthorRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetAuthorByIdQueryResult> Handle(GetAuthorByIdQuery request, CancellationToken cancellationToken)
        {
            var author = await _repository.GetByIdAsync(request.Id);
            if (author == null)
                throw new Exception($"Author with id {request.Id} not found");

            return new GetAuthorByIdQueryResult
            {
                Id = author.Id,
                Name = author.Name,
                Surname = author.Surname,
                CreatedDate = author.CreatedDate,
                UpdatedDate = author.UpdatedDate
            };
        }
    }
}

