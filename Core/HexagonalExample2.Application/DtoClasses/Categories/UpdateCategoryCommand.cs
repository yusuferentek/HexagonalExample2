using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Categories
{
    public class UpdateCategoryCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}

