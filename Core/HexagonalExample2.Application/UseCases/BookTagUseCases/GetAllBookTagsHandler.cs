using HexagonalExample2.Application.DtoClasses.BookTags;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.BookTagUseCases
{
    public class GetAllBookTagsHandler : IRequestHandler<GetAllBookTagsQuery, List<GetAllBookTagsQueryResult>>
    {
        private readonly IBookTagRepository _repository;

        public GetAllBookTagsHandler(IBookTagRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetAllBookTagsQueryResult>> Handle(GetAllBookTagsQuery request, CancellationToken cancellationToken)
        {
            var bookTags = await _repository.GetAllAsync();
            return bookTags.Select(bt => new GetAllBookTagsQueryResult
            {
                Id = bt.Id,
                BookId = bt.BookId,
                BookTitle = bt.Book?.Title,
                TagId = bt.TagId,
                TagName = bt.Tag?.Name,
                CreatedDate = bt.CreatedDate
            }).ToList();
        }
    }
}

