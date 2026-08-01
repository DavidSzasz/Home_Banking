using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Model;
using Services;
using Services.DTOs;

namespace Home_Banking.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        //DI
        private readonly HomeBankingDbContext _context;
        private readonly TwooFA _TwooFA;
        private readonly PasswordHasher _hash;

        public UserController(HomeBankingDbContext context, TwooFA twoFA, PasswordHasher hash)
        {
            _context = context;
            _TwooFA = twoFA;
            _hash = hash;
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
        [HttpPost("registration")]
        public async Task<ActionResult<User>> CreateUser([FromBody] RegisterDTO registration)
        {
            if(registration == null)
            {
                return BadRequest();
            }

            bool userExists = await _context.User.AnyAsync(u => u.Username == registration.Username);
            if (userExists)
            {
                return BadRequest(new { message = "Username is already taken." });
            }

            var createNewUser = new User
            {
                Username = registration.Username,
                PasswordHash = _hash.Hash(registration.Password),
                TwoFactorSecret = _TwooFA.GenerateBase32SecretKey(),
                FullName = registration.FullName,
                BirthDate = registration.BirthDate,
                BirthAddress = registration.BirthAddress,
                Nationality = registration.Nationality,
                MotherName = registration.MotherName
            };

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
            bool passwordIsValid = _hash.VerifyHashedPassword(login.Password, user.PasswordHash);
            if(!passwordIsValid)
            {
                return BadRequest(new {errorCode = 401, message = "Invalid username or password"});
            }

            //Verify the Totp
            bool isValidTotp = _TwooFA.ValidateOtp(login.Username, login.TwoFactorSecret, login.SixDigitCode);
            if (!isValidTotp)
            {
                return BadRequest(new { error = 401, message = "Invalid 2fa code." });
            }

            return Ok(new {message = "Login successful."});
        }

    }
}
