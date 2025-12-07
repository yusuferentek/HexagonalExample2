using HexagonalExample2.Application.DtoClasses.Authors;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.AuthorUseCases
{
    public class GetAllAuthorsHandler : IRequestHandler<GetAllAuthorsQuery, List<GetAllAuthorsQueryResult>>
    {
        private readonly IAuthorRepository _repository;

        public GetAllAuthorsHandler(IAuthorRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetAllAuthorsQueryResult>> Handle(GetAllAuthorsQuery request, CancellationToken cancellationToken)
        {
            var authors = await _repository.GetAllAsync();
            return authors.Select(a => new GetAllAuthorsQueryResult
            {
                Id = a.Id,
                Name = a.Name,
                Surname = a.Surname,
                CreatedDate = a.CreatedDate
            }).ToList();
        }
    }
}

