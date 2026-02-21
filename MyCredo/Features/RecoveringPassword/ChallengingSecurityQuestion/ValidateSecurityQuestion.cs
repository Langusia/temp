using Core.BPM.Attributes;
using MediatR;

namespace MyCredo.Features.RecoveringPassword.ChallengingSecurityQuestion;

[BpmProducer(typeof(SecurityQuestionValidated))]
public record ValidateSecurityQuestion(Guid DocumentId) : IRequest<int>;

public class ValidateSecurityQuestionHandler() : IRequestHandler<ValidateSecurityQuestion, int>
{
    public Task<int> Handle(ValidateSecurityQuestion request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}