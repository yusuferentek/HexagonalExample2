using HexagonalExample2.Application.DtoClasses.Books;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.BookUseCases
{
    public class GetBookByIdHandler : IRequestHandler<GetBookByIdQuery, GetBookByIdQueryResult>
    {
        private readonly IBookRepository _repository;

        public GetBookByIdHandler(IBookRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetBookByIdQueryResult> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            var book = await _repository.GetByIdAsync(request.Id);
            if (book == null)
                throw new Exception($"Book with id {request.Id} not found");

            return new GetBookByIdQueryResult
            {
                Id = book.Id,
                Title = book.Title,
                AuthorId = book.AuthorId,
                AuthorName = book.Author?.Name,
                AuthorSurname = book.Author?.Surname,
                CategoryId = book.CategoryId,
                CategoryName = book.Category?.Name,
                CreatedDate = book.CreatedDate,
                UpdatedDate = book.UpdatedDate
            };
        }
    }
}

