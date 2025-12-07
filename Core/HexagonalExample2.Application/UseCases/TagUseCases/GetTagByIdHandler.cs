using HexagonalExample2.Application.DtoClasses.Tags;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.TagUseCases
{
    public class GetTagByIdHandler : IRequestHandler<GetTagByIdQuery, GetTagByIdQueryResult>
    {
        private readonly ITagRepository _repository;

        public GetTagByIdHandler(ITagRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetTagByIdQueryResult> Handle(GetTagByIdQuery request, CancellationToken cancellationToken)
        {
            var tag = await _repository.GetByIdAsync(request.Id);
            if (tag == null)
                throw new Exception($"Tag with id {request.Id} not found");

            return new GetTagByIdQueryResult
            {
                Id = tag.Id,
                Name = tag.Name,
                CreatedDate = tag.CreatedDate,
                UpdatedDate = tag.UpdatedDate
            };
        }
    }
}

