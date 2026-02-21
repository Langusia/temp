using Core.BPM.Attributes;
using MediatR;

namespace MyCredo.Features.RecoveringPassword.IdentifyingFace;

[BpmProducer(typeof(IdentifiedFace))]
public record IdentifyFace(Guid DocumentId) : IRequest<int>;

public record IdentifyFaceHandler() : IRequestHandler<IdentifyFace, int>
{
    public Task<int> Handle(IdentifyFace request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}