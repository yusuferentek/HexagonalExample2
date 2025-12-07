using HexagonalExample2.Application.DtoClasses.BookTags;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.BookTagUseCases
{
    public class UpdateBookTagHandler : IRequestHandler<UpdateBookTagCommand, Unit>
    {
        private readonly IBookTagRepository _repository;

        public UpdateBookTagHandler(IBookTagRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateBookTagCommand request, CancellationToken cancellationToken)
        {
            var bookTag = await _repository.GetByIdAsync(request.Id);
            if (bookTag == null)
                throw new Exception($"BookTag with id {request.Id} not found");

            bookTag.BookId = request.BookId;
            bookTag.TagId = request.TagId;

            await _repository.UpdateAsync(bookTag);
            return Unit.Value;
        }
    }
}

