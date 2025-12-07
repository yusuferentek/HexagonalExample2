using MediatR;

namespace HexagonalExample2.Application.DtoClasses.Categories
{
    public class DeleteCategoryCommand : IRequest<Unit>
    {
        public int Id { get; set; }
    }
}

