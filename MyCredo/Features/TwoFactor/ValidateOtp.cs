using Core.BPM.Application.Managers;
using Core.BPM.Attributes;
using MediatR;
using MyCredo.Features.Loan.OtpValidate;
using MyCredo.Features.RecoveringPassword.CheckingCard;

namespace MyCredo.Features.TwoFactor;

[BpmProducer(typeof(OtpValidated))]
public record ValidateOtp(Guid DocumentId) : IRequest<long>;

public record ValidateOtpHandler : IRequestHandler<ValidateOtp, long>
{
    private readonly BpmStore<TwoFactor, ValidateOtp> _bpm;

    public ValidateOtpHandler(BpmStore<TwoFactor, ValidateOtp> bpm)
    {
        _bpm = bpm;
    }

    public async Task<long> Handle(ValidateOtp request, CancellationToken cancellationToken)
    {
        var processState = await _bpm.AggregateProcessStateAsync(request.DocumentId, cancellationToken);
        if (!processState.ValidateFor<ValidateOtp>())
            return 0;

        //BL

        processState.AppendEvent(x => x.ValidateOtp(true));

        await _bpm.SaveChangesAsync(cancellationToken);
        return 9;
    }
}