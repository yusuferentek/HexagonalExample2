using HexagonalExample2.Application.DtoClasses.Categories;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.CategoryUseCases
{
    public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, Unit>
    {
        private readonly ICategoryRepository _repository;

        public DeleteCategoryHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            if (!await _repository.ExistsAsync(request.Id))
                throw new Exception($"Category with id {request.Id} not found");

            await _repository.DeleteAsync(request.Id);
            return Unit.Value;
        }
    }
}

