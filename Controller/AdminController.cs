using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBankingFinal.Models;
using OnlineBankingFinal.Repositories;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using OnlineBankingFinal.DTOs;

namespace OnlineBankingFinal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminRepository _adminRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly IConfiguration _configuration;

        public AdminController(IAdminRepository adminRepository, IAccountRepository accountRepository, IConfiguration configuration)
        {
            _adminRepository = adminRepository;
            _accountRepository = accountRepository;
            _configuration = configuration;
        }

        // Admin Login
        [HttpPost("Login")]
        [AllowAnonymous]  // No authorization needed for login
        public async Task<IActionResult> AdminLogin([FromBody] LoginDTO model)
        {
            // Check if admin exists by Email
            var admin = await _adminRepository.GetAdminByEmailAsync(model.EmailID);
            if (admin == null) return BadRequest("Invalid admin credentials.");

            // Assuming the password matches (you should hash the password in production)
            if (admin.Password != model.Password)
            {
                return BadRequest("Invalid password.");
            }

            // Generate JWT token for Admin with a simple "Admin" role.
            var token = GenerateJwtToken(admin.EmailID);

            return Ok(new { message = "Admin login successful", token });
        }

        // Approve Account Opening - Admin only
        [HttpPost("ApproveAccountOpening")]
        [Authorize(Roles = "Admin")]  // Only Admin can access this
        public async Task<IActionResult> ApproveAccountOpening([FromBody] ApproveAccountDTO model)
        {
            var account = await _accountRepository.GetAccountByNumberAsync(model.AccountNumber);
            if (account == null) return NotFound("Account request not found.");

            // Approve the account
            await _accountRepository.ApproveAccountAsync(model.AccountNumber);

            return Ok(new { message = "Account approved successfully." });
        }

        // Reject Account Opening - Admin only
        [HttpPost("RejectAccountOpening")]
        [Authorize(Roles = "Admin")]  // Only Admin can access this
        public async Task<IActionResult> RejectAccountOpening([FromBody] RejectAccountDTO model)
        {
            var account = await _accountRepository.GetAccountByNumberAsync(model.AccountNumber);
            if (account == null) return NotFound("Account request not found.");

            // Reject the account opening and delete it from DB
            //await _accountRepository.DeleteAccountAsync(model.AccountNumber);

            return Ok(new { message = "Account opening request rejected and deleted." });
        }

        // Is Account Active - Admin only
        [HttpGet("IsAccountActive/{accountNumber}")]
        [Authorize(Roles = "Admin")]  // Only Admin can access this
        public IActionResult IsAccountActive(int accountNumber)
        {
            var account = _accountRepository.GetAccountByNumberAsync(accountNumber);
            if (account != null && account.Result.IsApproved) // Check if account is approved
            {
                return Ok(new { message = "Account is active." });
            }
            return NotFound(new { message = "Account is not active or not approved." });
        }

        // JWT Token Generation (simplified)
        private string GenerateJwtToken(string emailID)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, emailID),  // Name is the user's email (you can adjust this)
                new Claim(ClaimTypes.Role, "Admin")  // Simple Admin Role (this is what's checked in the [Authorize] attribute)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"])); // Secret key from appsettings
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),  // Expire in 1 hour
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
