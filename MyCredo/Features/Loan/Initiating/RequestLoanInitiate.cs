using Core.BPM.Application.Managers;
using Core.BPM.Attributes;
using MediatR;

namespace MyCredo.Features.Loan.Initiating;

[BpmProducer(typeof(CarPawnshopInitiated))]
public record RequestLoanInitiate : IRequest<RequestLoanInitiateResponse>
{
    public DigitalLoanProductTypeEnum ProductType { get; set; }
    public string? PromoCode { get; set; }
    public decimal Percent { get; set; }
    public decimal Amount { get; set; }
    public decimal EffectiveInterestRate { get; set; }
    public int Period { get; set; }
    public int UserId { get; set; }
    public string TraceId { get; set; }
}

public class RequestLoanInitiateHandler(BpmStore<RequestCarPawnshop, RequestLoanInitiate> manager) : IRequestHandler<RequestLoanInitiate, RequestLoanInitiateResponse>
{
    public async Task<RequestLoanInitiateResponse> Handle(RequestLoanInitiate request, CancellationToken cancellationToken)
    {
        var agg =
            await manager.StartProcess(x =>
                x.InitiateCarPawnshop(request.ProductType, request.PromoCode, request.Percent, 0, request.Amount, request.EffectiveInterestRate, request.Period), cancellationToken);

        throw new NotImplementedException();
    }
}