using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBankingFinal.DTOs;
using OnlineBankingFinal.Models;
using OnlineBankingFinal.Repositories;
using System.Linq;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IUserRepository _userRepository;
        private readonly ApplicationDbContext _context;  // Injecting ApplicationDbContext

        // Constructor to inject the dependencies
        public AccountController(IAccountRepository accountRepository, IUserRepository userRepository, ApplicationDbContext context)
        {
            _accountRepository = accountRepository;
            _userRepository = userRepository;
            _context = context;  // Assigning the context
        }

        // POST: api/Account/CreateAccount
        [HttpPost("CreateAccount")]
        [Authorize(Roles = "User")]  // Only authenticated users can access this endpoint
        public async Task<IActionResult> CreateAccount([FromBody] AccountCreateDTO model)
        {
            // Validate balance, it must be greater than zero
            if (model.Balance <= 0)
            {
                return BadRequest("Balance must be greater than zero.");
            }

            // Validate user ID and fetch user from the database
            var user = await _userRepository.GetUserByIdAsync(model.UserID);
            if (user == null)
            {
                return BadRequest("User not found.");
            }

            // Fetch valid account types directly from the database (without involving the repository)
            var validAccountTypes = await _context.AccountTypes.ToListAsync();  // Query directly from AccountTypes table
            if (validAccountTypes == null || !validAccountTypes.Any(type => type.AccountTypeID == model.AccountTypeID))
            {
                return BadRequest("Invalid account type.");
            }

            // Generate a 6-digit account number (between 100000 and 999999)
            // var random = new Random();
            // int accountNumber = random.Next(100000, 999999);

            // Check if the generated account number already exists (to avoid duplicates)
            // var existingAccount = await _context.Accounts
            //     .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);
            // if(existingAccount!=null)
            // {
            //     return BadRequest("Account already exists");
            // }

            // Create the account with the provided details
            var account = new Account
            {
                // Do NOT set AccountId, as it is an identity column
                // = accountNumber,  // Assign the generated account number
                UserID = model.UserID,
                AccountTypeID = model.AccountTypeID,
                Balance = model.Balance,
                TransactionPassword = model.TransactionPassword,  // Set the transaction password
                IsApproved = false // Account is initially pending approval
            };

            // Add the account to the database (EF Core will automatically handle the ID)
            await _accountRepository.AddAccountAsync(account);

            // Return success message
            return Ok(new { message = "Account creation request sent to admin for approval." });
        }
    }
}
