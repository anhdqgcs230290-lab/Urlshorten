//using ELibrary.MVC.ViewModels;
//using Microsoft.AspNetCore.Mvc;

//namespace ELibrary.MVC.Controllers
//{
//    public class QrCodeController : Controller
//    {
//        public IActionResult Index()
//        {
//            return View();
//        }
//    }
//}

using ELibrary.MVC.ViewModels;
using ELibrary.Services;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using System.Drawing.Imaging;

namespace ELibrary.MVC.Controllers
{
    public class QrCodeController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public QrCodeController(IWebHostEnvironment env)
        {
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Generate()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Generate(QrCodeVM qrCodeVM)
        {
            if (qrCodeVM == null || string.IsNullOrWhiteSpace(qrCodeVM.Url))
                return BadRequest("Field 'text' is required in request body.");

            var qrCodeService = new QrCodeService();
            var fileName = qrCodeService.Generate(qrCodeVM.Url);

            //var folder = Path.Combine(_env.WebRootPath ?? "wwwroot", "qrcodes");
            //if (!Directory.Exists(folder))
            //    Directory.CreateDirectory(folder);

            //var fileName = $"qr_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 6)}.png";
            //var filePath = Path.Combine(folder, fileName);

            //using var qrGenerator = new QRCodeGenerator();
            //using var qrData = qrGenerator.CreateQrCode(qrCodeVM.Url, QRCodeGenerator.ECCLevel.Q);
            //using var qrCode = new QRCode(qrData);
            ////using var bmp = qrCode.GetGraphic(qrCodeVM.PixelsPerModule > 0 ? qrCodeVM.PixelsPerModule : 20);
            //using var bmp = qrCode.GetGraphic(40);

            //// Lưu ảnh
            //bmp.Save(filePath, ImageFormat.Png);

            //// Tạo URL truy cập (giả sử site root)
            //var request = HttpContext.Request;
            //var baseUrl = $"{request.Scheme}://{request.Host}";
            //var publicUrl = $"{baseUrl}/qrcodes/{fileName}";
            return RedirectToAction(nameof(DisplayImage), new { fileName = fileName });
            //return View();
        }

        public IActionResult DisplayImage(string fileName)
        {
            var url = Path.Combine("/qrcodes", fileName);
            return View(model: url);
        }

    }
}
