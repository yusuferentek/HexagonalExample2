using HexagonalExample2.Application.DtoClasses.BookTags;
using HexagonalExample2.Domain.Entities;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.BookTagUseCases
{
    public class CreateBookTagHandler : IRequestHandler<CreateBookTagCommand, Unit>
    {
        private readonly IBookTagRepository _repository;

        public CreateBookTagHandler(IBookTagRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(CreateBookTagCommand request, CancellationToken cancellationToken)
        {
            BookTag bookTag = new BookTag()
            {
                BookId = request.BookId,
                TagId = request.TagId,
                CreatedDate = DateTime.Now
            };
           
            await _repository.CreateAsync(bookTag);
            return Unit.Value;
        }
    }
}

