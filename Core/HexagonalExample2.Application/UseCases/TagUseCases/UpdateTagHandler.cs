using HexagonalExample2.Application.DtoClasses.Tags;
using HexagonalExample2.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalExample2.Application.UseCases.TagUseCases
{
    public class UpdateTagHandler : IRequestHandler<UpdateTagCommand, Unit>
    {
        private readonly ITagRepository _repository;

        public UpdateTagHandler(ITagRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateTagCommand request, CancellationToken cancellationToken)
        {
            var tag = await _repository.GetByIdAsync(request.Id);
            if (tag == null)
                throw new Exception($"Tag with id {request.Id} not found");

            tag.Name = request.Name;

            await _repository.UpdateAsync(tag);
            return Unit.Value;
        }
    }
}

