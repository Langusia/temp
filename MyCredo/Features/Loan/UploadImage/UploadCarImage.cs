using Core.BPM.Application.Managers;
using Core.BPM.Attributes;
using MediatR;

namespace MyCredo.Features.Loan.UploadImage;

[BpmProducer(typeof(UploadedImage))]
public record UploadImage : IRequest<bool>
{
    public string Image { get; set; }
    public string Extension { get; set; }
    public string ImageName { get; set; }
    public long CustomerId { get; set; }
    public DigitalLoanProductTypeEnum ProductType { get; set; }
    public Guid ProcessId { get; set; }
};

internal class UploadImageHandler : IRequestHandler<UploadImage, bool>
{
    private readonly BpmStore<RequestCarPawnshop, UploadImage> _bpm;

    public UploadImageHandler(
        BpmStore<RequestCarPawnshop, UploadImage> bpm)
    {
        _bpm = bpm;
    }

    public async Task<bool> Handle(UploadImage request, CancellationToken cancellationToken)
    {
        var s = await _bpm.AggregateProcessStateAsync(request.ProcessId, cancellationToken);


        var ss = s.AppendEvent(x => x.Upload());
        return true;
    }

    private async Task<bool> UploadImage(string imagePath, string userFolderPath, string image, CancellationToken cancellationToken)
    {
        try
        {
            using var stream = new FileStream(imagePath, FileMode.Create, FileAccess.Write);
            using var memoryStream = new MemoryStream(Convert.FromBase64String(image));
            await memoryStream.CopyToAsync(stream, cancellationToken);
            return true;
        }
        catch (OperationCanceledException)
        {
            if (Directory.Exists(userFolderPath))
                Directory.Delete(userFolderPath, true);
            return false;
        }
    }
}