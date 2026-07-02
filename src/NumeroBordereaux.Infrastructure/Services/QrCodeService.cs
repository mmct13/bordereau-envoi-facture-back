using QRCoder;

namespace NumeroBordereaux.Infrastructure.Services;

public class QrCodeService
{
    public string GenerateQrCodeData(string content)
    {
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrCodeData);
        var qrCodeAsPngByteArr = qrCode.GetGraphic(20);
        return Convert.ToBase64String(qrCodeAsPngByteArr);
    }
}
