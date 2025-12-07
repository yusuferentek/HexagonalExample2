using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Categories
{
    public class CreateCategoryCommand : IRequest<Unit>
    {
        public string Name { get; set; }
    }
}

