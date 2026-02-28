namespace BadgeSystem.API.Utils;

public static class BadgeHelper
{
    public static string GenerateBadgeCode()
    {
        // Genera un codice badge univoco formato: BADGE-XXXXXXXX
        return $"BADGE-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }

    public static byte[] GenerateQRCode(string badgeCode)
    {
        // Genera un QR code per il badge
        using var qrGenerator = new QRCoder.QRCodeGenerator();
        var qrCodeData = qrGenerator.CreateQrCode(badgeCode, QRCoder.QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new QRCoder.PngByteQRCode(qrCodeData);
        return qrCode.GetGraphic(20);
    }
}
