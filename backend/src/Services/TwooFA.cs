using OtpNet;

namespace Services
{
    public class TwooFA
    {
        //Application name
        //public string Issuer = "Home Banking";

        //generate the 2fa secret key in the constructor
        //public TwooFA(string issuer)
        //{
        //    Issuer = issuer;
        //}
        //empty constructore for DI
        //public TwooFA()
        //{
        //}

        // Base32 Secret Key generation
        public string GenerateTotp()
        {        
            //binery
            byte[] SecretKey = KeyGeneration.GenerateRandomKey();
            //name of application
            string Base32SecretKey = Base32Encoding.ToString(SecretKey);

            return Base32SecretKey;
        }
    }
}
