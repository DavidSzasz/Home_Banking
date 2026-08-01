using Microsoft.EntityFrameworkCore;
using OtpNet;
using QRCoder;
using Repository.Data;
using Repository.Model;
using System.Threading.Tasks;

namespace Services
{
    public class TwooFA
    {
        private readonly HomeBankingDbContext _context;

        //Application name
        public string Issuer = "HomeBanking";

        public TwooFA()
        { 
        
        }

        // Base32 Secret Key generation
        public string GenerateBase32SecretKey()
        {
            //binery
            byte[] SecretKey = KeyGeneration.GenerateRandomKey();
            //name of application
            string Base32SecretKey = Base32Encoding.ToString(SecretKey);

            return Base32SecretKey;
        }

        // QR Code generation
        public byte[] GenerateQrCode(string Base32SecretKey, string User)
        {
            string escapedIssuer = Uri.EscapeDataString(Issuer);
            string escapedUser = Uri.EscapeDataString(User);

            string otpUri = $"otpauth://totp/{escapedIssuer}:{User}?secret={Base32SecretKey}&issuer={escapedIssuer}&digits=6&period=30";

            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(otpUri, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrCodeImage = qrCode.GetGraphic(10);

            return qrCodeImage;
        }

        //Totp Validation
        public bool ValidateOtp(string username, string TwoFactorSecret, string sixDigitCode)
        {
            var totp = new Totp(Base32Encoding.ToBytes(TwoFactorSecret));

            bool isValid = totp.VerifyTotp(sixDigitCode,
                out var timeStepMatched,
                VerificationWindow.RfcSpecifiedNetworkDelay);

            return isValid;
        }
    }
}
