namespace Services.DTOs
{
    public class LoginDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string SixDigitCode { get; set; }

        public string TwoFactorSecret { get; set; }
    }
}
