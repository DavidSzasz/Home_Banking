using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtpNet;
using Repository.Data;
using Repository.Model;
using Services;

namespace Home_Banking.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        //DI
        private readonly HomeBankingDbContext _context;
        private readonly TwooFA _TwooFA;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserController(HomeBankingDbContext context, TwooFA twoFA, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _TwooFA = twoFA;
            _passwordHasher = passwordHasher;
        }

        //Get User by Id
        [HttpGet("userByID/{id}")]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
            var user = await _context.User.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        //Create User
        [HttpPost]
        public async Task<ActionResult<User>> CreateUser(User createNewUser)
        {
            if(createNewUser == null)
            {
                return BadRequest();
            }

            createNewUser.TwoFactorSecret = _TwooFA.GenerateBase32SecretKey();

            _context.User.Add(createNewUser);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUserById), new {id = createNewUser.Id}, createNewUser);
        }

        //Get QR code
        [HttpGet("qr/{id}")]
        public async Task<IActionResult> GetQrCode(int id)
        {
            var user = await _context.User.FindAsync(id);
            if(user == null)
            {
                return NotFound();
            }

            byte[] qrCode = _TwooFA.GenerateQrCode(user.TwoFactorSecret, user.Username);

            return File(qrCode, "image/png");
        }

        //Login
        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginDTO login)
        {
            var user = await _context.User.FirstOrDefaultAsync(u => u.Username == login.Username);

            //Verify the username
            if (user == null)
            {
                return BadRequest(new { errorCode = 401, message = "Invalid username or password." });
            }

            //verify the hashed password
            var userPassword = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, login.Password);
            if(userPassword == PasswordVerificationResult.Failed)
            {
                return BadRequest(new {errorCode = 401, message = "Invalid username or password"});
            }

            //Verify the Totp
            var isValidTotp = _TwooFA.ValidateOtp(login.Username, login.TwoFactorSecret, login.SixDigitCode);
            if (!isValidTotp)
            {
                return BadRequest(new { error = 401, message = "Invalid 2fa code." });
            }

            return Ok(new {message = "Login successful."});
        }

    }
}
