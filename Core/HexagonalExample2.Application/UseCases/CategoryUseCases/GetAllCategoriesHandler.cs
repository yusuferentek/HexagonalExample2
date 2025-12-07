using HexagonalExample2.Application.DtoClasses.Categories;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.CategoryUseCases
{
    public class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, List<GetAllCategoriesQueryResult>>
    {
        private readonly ICategoryRepository _repository;

        public GetAllCategoriesHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetAllCategoriesQueryResult>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _repository.GetAllAsync();
            return categories.Select(c => new GetAllCategoriesQueryResult
            {
                Id = c.Id,
                Name = c.Name,
                CreatedDate = c.CreatedDate
            }).ToList();
        }
    }
}

