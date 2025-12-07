using HexagonalExample2.Application.DtoClasses.Tags;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.TagUseCases
{
    public class GetAllTagsHandler : IRequestHandler<GetAllTagsQuery, List<GetAllTagsQueryResult>>
    {
        private readonly ITagRepository _repository;

        public GetAllTagsHandler(ITagRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetAllTagsQueryResult>> Handle(GetAllTagsQuery request, CancellationToken cancellationToken)
        {
            var tags = await _repository.GetAllAsync();
            return tags.Select(t => new GetAllTagsQueryResult
            {
                Id = t.Id,
                Name = t.Name,
                CreatedDate = t.CreatedDate
            }).ToList();
        }
    }
}

