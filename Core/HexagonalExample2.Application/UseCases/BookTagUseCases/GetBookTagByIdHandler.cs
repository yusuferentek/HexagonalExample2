using HexagonalExample2.Application.DtoClasses.BookTags;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.BookTagUseCases
{
    public class GetBookTagByIdHandler : IRequestHandler<GetBookTagByIdQuery, GetBookTagByIdQueryResult>
    {
        private readonly IBookTagRepository _repository;

        public GetBookTagByIdHandler(IBookTagRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetBookTagByIdQueryResult> Handle(GetBookTagByIdQuery request, CancellationToken cancellationToken)
        {
            var bookTag = await _repository.GetByIdAsync(request.Id);
            if (bookTag == null)
                throw new Exception($"BookTag with id {request.Id} not found");

            return new GetBookTagByIdQueryResult
            {
                Id = bookTag.Id,
                BookId = bookTag.BookId,
                BookTitle = bookTag.Book?.Title,
                TagId = bookTag.TagId,
                TagName = bookTag.Tag?.Name,
                CreatedDate = bookTag.CreatedDate,
                UpdatedDate = bookTag.UpdatedDate
            };
        }
    }
}

