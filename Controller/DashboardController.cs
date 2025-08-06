using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBankingFinal.DTOs;
using OnlineBankingFinal.Models;
using OnlineBankingFinal.Repositories;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]  // This ensures that all actions in this controller require authentication
    public class DashboardController : ControllerBase
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IBeneficiaryRepository _beneficiaryRepository;

        public DashboardController(IAccountRepository accountRepository, ITransactionRepository transactionRepository, IBeneficiaryRepository beneficiaryRepository)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _beneficiaryRepository = beneficiaryRepository;
        }

        // GET: api/Dashboard/AccountSummary/{userId}
        [HttpGet("AccountSummary/{userId}")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> AccountSummary(int userId)
        {
            // Get all accounts for the user
            var accounts = await _accountRepository.GetAllAccountsAsync();

            // Find the account of the user using UserID
            var userAccount = accounts.FirstOrDefault(a => a.UserID == userId);
            if (userAccount == null)
            {
                return NotFound("Account not found.");
            }

            // Return the account summary with AccountType details
            return Ok(new
            {
                AccountNumber = userAccount.AccountNumber,
                Balance = userAccount.Balance,
                AccountTypeID = userAccount.AccountTypeID,  // Include AccountTypeID
                AccountTypeName = userAccount.AccountType.AccountTypeName  // Include AccountTypeName
            });
        }


        // GET: api/Dashboard/AccountStatement?startDate={startDate}&endDate={endDate}
        [HttpGet("AccountStatement")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> AccountStatement([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            // Get the current user's ID (from claims or JWT token)
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; // Get the User ID from the token
            if (userId == null)
            {
                return Unauthorized("User is not authenticated");
            }

            // Fetch the user's account details using the userId
            var account = await _accountRepository.GetAccountByNumberAsync(int.Parse(userId)); // Assuming method by userId
            if (account == null)
            {
                return NotFound("Account not found");
            }

            // Fetch all transactions for the given account number
            var transactions = await _transactionRepository.GetTransactionsByAccountNumberAsync(account.AccountNumber); // Updated method
            if (transactions == null || !transactions.Any()) // Ensure transactions is a collection
            {
                return NotFound("No transactions found for this account.");
            }

            // Filter the transactions based on the date range
            var filteredTransactions = transactions
                .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate)
                .Select(t => new
                {
                    t.TransactionID,
                    t.AccountNumber,
                    t.Amount,
                    TransactionType = t.TransactionType.TransactionTypeName, // Use TransactionTypeName instead of ID
                    t.TransactionDate,
                    t.ReceiverAccountNumber
                })
                .ToList();

            // Prepare the response object, combining account details and filtered transactions
            var accountStatement = new
            {
                AccountNumber = account.AccountNumber,
                Balance = account.Balance,
                Transactions = filteredTransactions
            };

            // Return the account statement with account details and transactions
            return Ok(accountStatement);
        }



        // POST: api/Dashboard/ChangePassword
        [HttpPost("ChangePassword")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO model)
        {
            // Logic to change password
            var account = await _accountRepository.GetAccountByNumberAsync(model.AccountNumber);
            if (account == null) return NotFound("Account not found.");

            // Update password logic (for simplicity assuming the account password is updated directly)
            account.User.Password = model.NewTransactionPassword;
            await _accountRepository.UpdateAccountAsync(account);
            return Ok(new { message = "Password updated successfully." });
        }

        // GET: api/Dashboard/SeeBeneficiaries
        [HttpGet("SeeBeneficiaries")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> SeeBeneficiaries()
        {
            // Get the userId from JWT token
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
            {
                return Unauthorized("User is not authenticated.");
            }

            // Get the beneficiaries for the user
            var beneficiaries = await _beneficiaryRepository.GetBeneficiariesByUserIdAsync(int.Parse(userId)); // Fetch beneficiaries by userId

            if (beneficiaries == null || !beneficiaries.Any())
            {
                return NotFound("No beneficiaries found.");
            }

            // Prepare the response object with beneficiary details
            var beneficiaryDetails = beneficiaries.Select(b => new
            {
                b.BeneficiaryID,
                b.BeneficiaryName,
                b.BeneficiaryAccountNumber,
                AccountTypeName = b.AccountType.AccountTypeName  // Beneficiary Account Type Name
            }).ToList();

            return Ok(new { Beneficiaries = beneficiaryDetails });
        }
    


    }
}
