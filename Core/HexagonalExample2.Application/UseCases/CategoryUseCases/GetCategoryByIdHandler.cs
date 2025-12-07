using HexagonalExample2.Application.DtoClasses.Categories;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.CategoryUseCases
{
    public class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, GetCategoryByIdQueryResult>
    {
        private readonly ICategoryRepository _repository;

        public GetCategoryByIdHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetCategoryByIdQueryResult> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var category = await _repository.GetByIdAsync(request.Id);
            if (category == null)
                throw new Exception($"Category with id {request.Id} not found");

            return new GetCategoryByIdQueryResult
            {
                Id = category.Id,
                Name = category.Name,
                CreatedDate = category.CreatedDate,
                UpdatedDate = category.UpdatedDate
            };
        }
    }
}

