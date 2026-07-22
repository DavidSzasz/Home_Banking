using Microsoft.AspNetCore.Mvc;
using Repository.Data;
using Repository.Model;

namespace Home_Banking.Controllers
{
    [Route("user/[conroller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly HomeBankingDbContext _context; 

        public UserController(HomeBankingDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
            var user = await _context.User.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<User>> CreateUser(User createNewUser)
        {
            if(createNewUser == null)
            {
                return BadRequest();
            }

            _context.User.Add(createNewUser);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUserById), new {id = createNewUser.Id}, createNewUser);
        }
    }
}
