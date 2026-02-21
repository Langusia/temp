using Core.BPM.Application.Managers;
using Core.BPM.Attributes;
using MediatR;
using MyCredo.Common;

namespace MyCredo.Features.Loan.Finish;

[BpmProducer(typeof(FinishedRequestCarPawnshop))]
public record FinishCarPawnshop : IRequest<bool>
{
    public Guid ProcessId { get; set; }
    public ChannelTypeEnum Channel { get; set; }
    public int UserId { get; set; }
}

internal class FinishRequestCarPawnshopHandler(
    BpmStore<RequestCarPawnshop, FinishCarPawnshop> manager
)
    : IRequestHandler<FinishCarPawnshop, bool>
{
    public async Task<bool> Handle(FinishCarPawnshop request, CancellationToken cancellationToken)
    {
        var s = await manager.AggregateProcessStateAsync(request.ProcessId, cancellationToken);


        return true;
    }
}