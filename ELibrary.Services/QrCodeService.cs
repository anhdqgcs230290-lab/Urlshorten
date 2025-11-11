using QRCoder;
using System.Drawing.Imaging;

namespace ELibrary.Services
{
    public class QrCodeService
    {
        public string Generate(string url)
        {
            var fileName = string.Empty;
            if (string.IsNullOrWhiteSpace(url))
                return fileName;

            //var folder = Path.Combine(_env.WebRootPath ?? "wwwroot", "qrcodes");
            var rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var folder = Path.Combine(rootPath, "qrcodes");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            fileName = $"qr_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 6)}.png";
            var filePath = Path.Combine(folder, fileName);

            using var qrGenerator = new QRCodeGenerator();
            using var qrData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new QRCode(qrData);
            //using var bmp = qrCode.GetGraphic(qrCodeVM.PixelsPerModule > 0 ? qrCodeVM.PixelsPerModule : 20);
            using var bmp = qrCode.GetGraphic(40);

            // Lưu ảnh
            bmp.Save(filePath, ImageFormat.Png);

            // Tạo URL truy cập (giả sử site root)
            //var request = HttpContext.Request;
            //var baseUrl = $"{request.Scheme}://{request.Host}";
            //var publicUrl = $"{baseUrl}/qrcodes/{fileName}";
            return $"/qrcodes/{fileName}";
        }


    }
}
