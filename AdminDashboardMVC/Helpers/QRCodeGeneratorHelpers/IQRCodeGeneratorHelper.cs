namespace AdminDashboardMVC.Helpers.QRCodeGeneratorHelpers
{
    public interface IQRCodeGeneratorHelper
    {
        byte[] GenerateQRCode(string text);
    }
}
