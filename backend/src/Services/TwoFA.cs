using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using OtpNet;
using Repository.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class TwoFA
    {
        //binery
        public byte[] SecretKey { get; set; }
        //capital letter + 2-7 numbers
        public string Base32SecretKey { get; set; }
        //name of application
        public string Issuer = "Home Banking";
        //User id
        public string User {  get; set; }

        public TwoFA(byte[] secretKey, string base32SecretKey,string issuer, string user)
        {
            SecretKey = KeyGeneration.GenerateRandomKey();
            Base32SecretKey = Base32Encoding.ToString(SecretKey);

            secretKey = SecretKey;
            base32SecretKey = Base32SecretKey;
            issuer = Issuer;
            user = User;
        }


    }
}
