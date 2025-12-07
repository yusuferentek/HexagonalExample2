using HexagonalExample2.Application.DtoClasses.Categories;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.CategoryUseCases
{
    public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, Unit>
    {
        private readonly ICategoryRepository _repository;

        public UpdateCategoryHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _repository.GetByIdAsync(request.Id);
            if (category == null)
                throw new Exception($"Category with id {request.Id} not found");

            category.Name = request.Name;

            await _repository.UpdateAsync(category);
            return Unit.Value;
        }
    }
}

