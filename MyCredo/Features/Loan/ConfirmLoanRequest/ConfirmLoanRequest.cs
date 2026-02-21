using Core.BPM.Application.Managers;
using Core.BPM.Attributes;
using MediatR;
using MyCredo.Common;

namespace MyCredo.Features.Loan.ConfirmLoanRequest;

[BpmProducer(typeof(ConfirmedCarPawnshop))]
public record ConfirmLoanRequest(Guid ProcessId, string TraceId, int UserId, ChannelTypeEnum Channel) : IRequest<AggregateResult<bool>>;

public class ConfirmRequestLoanHandler(
    BpmStore<RequestCarPawnshop, ConfirmLoanRequest> manager
) : IRequestHandler<ConfirmLoanRequest, AggregateResult<bool>>
{
    public async Task<AggregateResult<bool>> Handle(ConfirmLoanRequest request, CancellationToken cancellationToken)
    {
        var aggregateState = await manager.AggregateProcessStateAsync(request.ProcessId, cancellationToken);
        var matched = aggregateState.ValidateFor<ConfirmLoanRequest>();
        if (!matched)
            return null;

        //BL

        //aggregateState.AppendEvent(x => x.ConfirmedCarPawnshop(request.TraceId, request.UserId, request.Channel));

        throw new NotImplementedException();
    }
}