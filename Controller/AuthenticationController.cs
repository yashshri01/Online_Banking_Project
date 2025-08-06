using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;
using OnlineBankingFinal.Models;
using OnlineBankingFinal.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using OnlineBankingFinal.DTOs;

namespace OnlineBankingFinal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthenticationController(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        // Login endpoint: Authenticate user via email and password
        // In-memory dictionary to track failed attempts for users (it will reset on app restart)
        private static Dictionary<string, int> _failedLoginAttempts = new Dictionary<string, int>();

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO model)
        {
            // Get the user by EmailID
            var user = await _userRepository.GetUserByEmailAsync(model.EmailID);
            if (user == null)
            {
                return BadRequest("Invalid login credentials.");
            }

            // Check if the account is locked after 3 failed login attempts
            if (_failedLoginAttempts.ContainsKey(model.EmailID) && _failedLoginAttempts[model.EmailID] >= 3)
            {
                return BadRequest("Your account is temporarily locked. Please reset your password.");
            }

            // Authenticate the user (password should be hashed and checked in production)
            if (!_userRepository.VerifyPassword(user.Password, model.Password))
            {
                // Increment failed login attempts
                if (_failedLoginAttempts.ContainsKey(model.EmailID))
                {
                    _failedLoginAttempts[model.EmailID]++;
                }
                else
                {
                    _failedLoginAttempts[model.EmailID] = 1; // First failed attempt
                }

                return BadRequest("Invalid password.");
            }

            // Reset failed login attempts after successful login
            if (_failedLoginAttempts.ContainsKey(model.EmailID))
            {
                _failedLoginAttempts[model.EmailID] = 0; // Reset the failed attempts
            }

            // Generate JWT token after successful authentication
            var token = GenerateJwtToken(user);
            return Ok(new { message = "Login successful", token });
        }


        // Register endpoint: Register user for internet banking
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO model)
        {
            // Check if the user exists by EmailID or MobileNumber
            var user = await _userRepository.GetUserByEmailAsync(model.EmailID);
            if (user != null) return BadRequest("A user with this email already exists.");

            user = await _userRepository.GetUserByMobileAsync(model.MobileNumber);
            if (user != null) return BadRequest("A user with this mobile number already exists.");

            // Create a new user and populate it with the registration data
            user = new User
            {
                FullName = model.FullName,
                MobileNumber = model.MobileNumber,
                EmailID = model.EmailID,
                Password = _userRepository.HashPassword(model.Password),  // Hash password before saving
                Title = model.Title,
                AadharCardNumber = model.AadharCardNumber,
                DateOfBirth = model.DateOfBirth,
                Address = model.Address,
                OccupationType = model.OccupationType,
                SourceOfIncome = model.SourceOfIncome,
                GrossAnnualIncome = model.GrossAnnualIncome,
                // No need to add Role here; assign it dynamically during JWT token generation
            };

            await _userRepository.AddUserAsync(user);
            return Ok(new { message = "User registered successfully." });
        }

        // Generate JWT Token
        private string GenerateJwtToken(User user)
        {
            // Here, assign the role dynamically
            var role = "User"; // Default role (You can determine the role based on user data)

            // You can also add logic here to determine the role, for example:
            if (user.EmailID == "admin@example.com")  // Example condition to set role to "Admin"
            {
                role = "Admin";
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,user.UserID.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.EmailID),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("role", role) // Add the dynamically set role claim
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"])); // Secret key from appsettings
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



        // Forgot Password endpoint: Initiate the password recovery process
        // [HttpPost("ForgotPassword")]
        // [Authorize(Roles ="User")] 
        // public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDTO model)
        // {
        //     var user = await _userRepository.GetUserByEmailAsync(model.EmailID);
        //     if (user == null) return BadRequest("User not found.");
        //     return Ok(new { message = "OTP sent to registered mobile." });
        // }

        // Set New Password endpoint: User sets a new password after verification
        [HttpPost("SetNewPassword")]
        public async Task<IActionResult> SetNewPassword([FromBody] SetNewPasswordDTO model)
        {
            // Fetch the user by their email (no authentication check required)
            var user = await _userRepository.GetUserByEmailAsync(model.EmailID);
            if (user == null)
            {
                return BadRequest("User not found.");
            }

            // Proceed to update the password
            user.Password = _userRepository.HashPassword(model.NewPassword); // Hash the new password before saving
            await _userRepository.UpdateUserAsync(user);

            return Ok(new { message = "Password updated successfully." });
        }


        // Account Locked endpoint: Inform the user that their account is locked
        // [HttpPost("AccountLocked")]
        // public IActionResult AccountLocked()
        // {
        //     return BadRequest("Your account is locked. Please reset your password.");
        // }
    }
}
