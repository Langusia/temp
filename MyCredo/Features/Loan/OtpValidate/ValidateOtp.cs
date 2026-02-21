using Core.BPM.Application.Managers;
using Core.BPM.Attributes;
using MediatR;
using MyCredo.Common;

namespace MyCredo.Features.Loan.OtpValidate;

[BpmProducer(typeof(OtpValidated))]
public record ValidateOtp(Guid ProcessId, int UserId, ChannelTypeEnum Channel, string Otp) : IRequest<AggregateResult<bool>>;

internal class ValidateOtpCommandHandler(
    BpmStore<OtpValidation, ValidateOtp> _bpmManager
) : IRequestHandler<ValidateOtp, AggregateResult<bool>>
{
    public async Task<AggregateResult<bool>> Handle(ValidateOtp request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}