using HexagonalExample2.Application.DtoClasses.Categories;
using HexagonalExample2.Domain.Entities;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.CategoryUseCases
{
    public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, Unit>
    {
        private readonly ICategoryRepository _repository;

        public CreateCategoryHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            Category category = new Category()
            {
                Name = request.Name,
                CreatedDate = DateTime.Now
            };
           
            await _repository.CreateAsync(category);
            return Unit.Value;
        }
    }
}

