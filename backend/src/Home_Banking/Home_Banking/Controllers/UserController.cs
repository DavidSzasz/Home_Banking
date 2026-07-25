using Microsoft.AspNetCore.Mvc;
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

        public UserController(HomeBankingDbContext context, TwooFA twoFA)
        {
            _context = context;
            _TwooFA = twoFA;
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

            createNewUser.TwoFactorSecret = _TwooFA.GenerateTotp();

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
    }
}
