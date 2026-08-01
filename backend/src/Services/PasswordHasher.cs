using System.Security.Cryptography;

namespace Services
{
    public class PasswordHasher 
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA512;

        // Generate PasswordHash
        public string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

            return $"{Convert.ToHexString(hash)}-{Convert.ToHexString(salt)}";       
        }

        // Verify password
        public bool VerifyHashedPassword(string password, string hashedPassword)
        {
            string[] parts = hashedPassword.Split('-');
            byte[] passwordHash = Convert.FromHexString(parts[0]);
            byte[] salt = Convert.FromHexString(parts[1]);

            byte[] inputHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

            //avoid timing attacks
            return CryptographicOperations.FixedTimeEquals(passwordHash, inputHash);
        }

    }
}
