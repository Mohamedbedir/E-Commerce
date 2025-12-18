using QRCoder;

namespace AdminDashboardMVC.Helpers.QRCodeGeneratorHelpers
{
    public class QRCodeGeneratorHelper : IQRCodeGeneratorHelper
    {
        public byte[] GenerateQRCode(string text)
        {
            byte[] QRCode = new byte[0];
            if (!string.IsNullOrEmpty(text))
            {
                QRCodeGenerator qRCodeGenerator = new QRCodeGenerator();
                // data in QRCode
                QRCodeData Data= qRCodeGenerator.CreateQrCode(text,QRCodeGenerator.ECCLevel.Q);
                // تحويل الداتا الي صوره نقطيه 
                BitmapByteQRCode bitmapByteQRCode = new BitmapByteQRCode(Data);
                QRCode = bitmapByteQRCode.GetGraphic(20);
            }
            return QRCode;
        }
    }
}