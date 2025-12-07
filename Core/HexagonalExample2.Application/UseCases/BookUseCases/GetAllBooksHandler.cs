using HexagonalExample2.Application.DtoClasses.Books;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.BookUseCases
{
    public class GetAllBooksHandler : IRequestHandler<GetAllBooksQuery, List<GetAllBooksQueryResult>>
    {
        private readonly IBookRepository _repository;

        public GetAllBooksHandler(IBookRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetAllBooksQueryResult>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {
            var books = await _repository.GetAllAsync();
            return books.Select(b => new GetAllBooksQueryResult
            {
                Id = b.Id,
                Title = b.Title,
                AuthorId = b.AuthorId,
                AuthorName = b.Author?.Name,
                AuthorSurname = b.Author?.Surname,
                CategoryId = b.CategoryId,
                CategoryName = b.Category?.Name,
                CreatedDate = b.CreatedDate
            }).ToList();
        }
    }
}

