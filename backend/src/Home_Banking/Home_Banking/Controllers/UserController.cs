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
        private readonly RegistrationReq _registrationReq;

        public UserController(HomeBankingDbContext context, TwooFA twoFA, PasswordHasher hash, RegistrationReq registrationReq)
        {
            _context = context;
            _TwooFA = twoFA;
            _hash = hash;
            _registrationReq = registrationReq;
        }

        //Get User by Id
        [HttpGet("userById/{id}")]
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
        public async Task<ActionResult<User>> CreateUser([FromBody] RegistrationDTO registration)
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

            #region//User validation
            if (!_registrationReq.IsValidUsername(registration.Username))
                return BadRequest(new { message = "The username is not valid." });
            if (!_registrationReq.IsValidPassword(registration.Password))
                return BadRequest(new { message = "The password is not valid." });
            if (!_registrationReq.IsValidFullname(registration.Fullname))
                return BadRequest(new { message = "The Fullname is not valid." });
            if (!_registrationReq.IsValidBirthDate(registration.BirthDate))
                return BadRequest(new { message = "The birth date is not valid." });
            if (!_registrationReq.IsValidBirthAddress(registration.BirthAddress))
                return BadRequest(new { message = "The birth address is not valid." });
            if (!_registrationReq.IsValidNationality(registration.Nationality))
                return BadRequest(new { message = "The nationality is not valid." });
            if (!_registrationReq.IsValidMothername(registration.Mothername))
                return BadRequest(new { message = "The mothername is not valid." });
            #endregion

            var NewUser = new User
            {
                Username = registration.Username,
                PasswordHash = _hash.Hash(registration.Password),
                TwoFactorSecret = _TwooFA.GenerateBase32SecretKey(),
                FullName = registration.Fullname,
                BirthDate = registration.BirthDate,
                BirthAddress = registration.BirthAddress,
                Nationality = registration.Nationality,
                MotherName = registration.Mothername
            };

            _context.User.Add(NewUser);
            await _context.SaveChangesAsync();

            #region//Email validation
            if (!_registrationReq.IsValidEmail(registration.EmailAddress))
                return BadRequest(new { message = "The email is not valid." });
            #endregion

            var NewEmail = new Email
            {
                EmailAddress = registration.EmailAddress,
                UserId = NewUser.Id
            };

            _context.Email.Add(NewEmail);
            await _context.SaveChangesAsync();

            #region//OfficialDocument validation - The official Documents are overly confidential!!!
            //if (!_registrationReq.IsValidIdentityCard(registration.IdentityCard))
            //    return BadRequest(new { message = "The identity card is not valid." });
            //if (!_registrationReq.IsValidPassportNumber(registration.IdentityCard))
            //    return BadRequest(new { message = "The passport number is not valid." });
            //if (!_registrationReq.IsValidAddressCardNumber(registration.AddressCard))
            //    return BadRequest(new { message = "The address card number is not valid." });
            //if (!_registrationReq.IsValidTaxIdentNumber(registration.TaxIdentificationNumber, NewUser.BirthDate))
            //    return BadRequest(new { message = "The tax identification number is not valid." });
            #endregion

            /*
            var NewOfficialDocument = new OfficialDocument
            {
                IdentityCard = registration.IdentityCard,
                Passport = registration.Passport,
                AddressCard = registration.AddressCard,
                TaxIdentificationNumber = registration.TaxIdentificationNumber,
                UserId = NewUser.Id
            };

            _context.OfficialDocument.Add(NewOfficialDocument);
            await _context.SaveChangesAsync();
            */

            #region//PhoneNumber validation
            if (!_registrationReq.IsValidPhoneNumber(registration.PhoneNumber))
                return BadRequest(new { message = "The phone number is not valid." });
            #endregion

            var NewPhone = new Phone
            {
                PhoneNumber = registration.PhoneNumber,
                UserId = NewUser.Id
            };

            _context.Phone.Add(NewPhone);
            await _context.SaveChangesAsync();

            var NewResidentialAddress = new ResidentialAddress
            {

            };

            _context.ResidentialAddress.Add(NewResidentialAddress);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserById), new {id = NewUser.Id}, NewUser);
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
            bool isValidTotp = _TwooFA.ValidateOtp(login.Username, user.TwoFactorSecret, login.SixDigitCode);
            if (!isValidTotp)
            {
                return BadRequest(new { error = 401, message = "Invalid 2fa code." });
            }

            return Ok(new {message = "Login successful."});
        }

    }
}
