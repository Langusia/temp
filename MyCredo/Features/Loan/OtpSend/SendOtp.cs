using Core.BPM.Application.Managers;
using Core.BPM.Attributes;
using MediatR;
using MyCredo.Common;

namespace MyCredo.Features.Loan.OtpSend;

[BpmProducer(typeof(OtpSent))]
public record SendOtp(Guid ProcessId, int UserId, ChannelTypeEnum Channel) : IRequest<AggregateResult<bool>>;

public class SendOtpCommandHandler(BpmStore<OtpValidation, SendOtp> _bs) : IRequestHandler<SendOtp, AggregateResult<bool>>
{
    public async Task<AggregateResult<bool>> Handle(SendOtp request, CancellationToken cancellationToken)
    {
        var state = await _bs.AggregateProcessStateAsync(request.ProcessId, cancellationToken);
        if (state.ValidateFor<SendOtp>())
            return null;

        //BL

        //state.AppendEvent(x => x.SendOtp());
        await _bs.SaveChangesAsync(cancellationToken);
        return null;
    }
}