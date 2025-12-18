using AdminDashboardMVC.Helpers.QRCodeGeneratorHelpers;
using AdminDashboardMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdminDashboardMVC.Controllers
{
    public class QRCodeController : Controller
    {
        private readonly IQRCodeGeneratorHelper qR;

        public QRCodeController(IQRCodeGeneratorHelper qR)
        {
            this.qR = qR;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(string text)
        {
            if (string.IsNullOrEmpty(text))
                return BadRequest();
            byte[] QRCodeAsByte=qR.GenerateQRCode(text);
            string QRCodeAsImageBase64 = $"data:image/png;base64,{Convert.ToBase64String(QRCodeAsByte)}";
            GenerateQrCodeViewModel model = new GenerateQrCodeViewModel();
            model.QRCodeImageUrl = QRCodeAsImageBase64;
            return View(model);
        }
    }
}
