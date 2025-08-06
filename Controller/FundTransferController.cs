using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBankingFinal.DTOs;
using OnlineBankingFinal.Models;
using OnlineBankingFinal.Repositories;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]  // Requires authentication for all actions in the controller
    public class FundTransferController : ControllerBase
    {
        private readonly IBeneficiaryRepository _beneficiaryRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionTypeRepository _transactionTypeRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAccountTypeRepository _accountTypeRepository;

        public FundTransferController(
            IBeneficiaryRepository beneficiaryRepository,
            ITransactionRepository transactionRepository,
            IAccountRepository accountRepository,
            ITransactionTypeRepository transactionTypeRepository,
            IAccountTypeRepository accountTypeRepository,
            IUserRepository userRepository)
        {
            _beneficiaryRepository = beneficiaryRepository;
            _transactionRepository = transactionRepository;
            _accountRepository = accountRepository;
            _transactionTypeRepository = transactionTypeRepository;
            _accountTypeRepository = accountTypeRepository;
            _userRepository = userRepository;
        }

        // POST: api/FundTransfer/AddBeneficiary
        [HttpPost("AddBeneficiary")]
        [Authorize(Roles = "User")]  // Requires the user to be authenticated
        public async Task<IActionResult> AddBeneficiary([FromBody] BeneficiaryDTO beneficiaryDTO)
        {
            // Get the logged-in user's ID from the token
            //var loggedInUserId = int.Parse(User.FindFirst("userID")?.Value); // Or use "sub" or "nameid" depending on your JWT claim
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int userId = int.Parse(userIdClaim);
            // Ensure the logged-in user matches the UserID in the DTO
            if (userId != beneficiaryDTO.UserID)
            {
                return Unauthorized("You are not authorized to add a beneficiary for this user.");
            }

            // Ensure the user exists
            var user = await _userRepository.GetUserByIdAsync(beneficiaryDTO.UserID);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            // Check if the AccountType exists
            var accountType = await _accountTypeRepository.GetAccountTypeByIdAsync(beneficiaryDTO.BeneficiaryAccountType);
            if (accountType == null)
            {
                return BadRequest("Invalid Account Type.");
            }

            // Create new Beneficiary and associate it with the user and account type
            var beneficiary = new Beneficiary
            {
                BeneficiaryName = beneficiaryDTO.BeneficiaryName,
                BeneficiaryAccountNumber = beneficiaryDTO.BeneficiaryAccountNumber,
                BeneficiaryAccountType = beneficiaryDTO.BeneficiaryAccountType,
                UserID = beneficiaryDTO.UserID, // Associate with the user
                AccountType = accountType // Link to the AccountType
            };

            // Save the new beneficiary
            await _beneficiaryRepository.AddBeneficiaryAsync(beneficiary);
            return Ok(new { message = "Beneficiary added successfully." });
        }

        // POST: api/FundTransfer/TransferFunds
        [HttpPost("TransferFunds")]
        [Authorize(Roles = "User")]  // Requires the user to be authenticated
        public async Task<IActionResult> TransferFunds([FromBody] FundTransferDTO transferModel)
        {
            // Validate transaction type ID
            var transactionType = await _transactionTypeRepository.GetTransactionTypeByIdAsync(transferModel.TransactionTypeID);
            if (transactionType == null)
            {
                return BadRequest("Invalid transaction type.");
            }

            // Get the logged-in user's ID from the token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int userId = int.Parse(userIdClaim);

            // Check if the sender's account exists
            var senderAccount = await _accountRepository.GetAccountByNumberAsync(transferModel.AccountNumber);
            if (senderAccount == null)
            {
                return BadRequest("Sender account not found.");
            }

            // Ensure the logged-in user matches the sender's account user
            if (senderAccount.UserID != userId)
            {
                return Unauthorized("You are not authorized to perform transactions from this account.");
            }

            // Check if the receiver's account exists
            var receiverAccount = await _accountRepository.GetAccountByNumberAsync(transferModel.ReceiverAccountNumber);
            if (receiverAccount == null)
            {
                return BadRequest("Receiver account not found.");
            }

            // Check if the sender has enough balance for the transfer
            if (senderAccount.Balance < transferModel.Amount)
            {
                return BadRequest("Insufficient funds in sender's account.");
            }

            // Deduct amount from sender's account
            senderAccount.Balance -= transferModel.Amount;
            await _accountRepository.UpdateAccountAsync(senderAccount);

            // Add transaction record
            var transaction = new Transaction
            {
                AccountNumber = senderAccount.AccountNumber,
                ReceiverAccountNumber = receiverAccount.AccountNumber,
                Amount = transferModel.Amount,
                TransactionDate = DateTime.Now,
                TransactionTypeID = transferModel.TransactionTypeID
            };

            await _transactionRepository.AddTransactionAsync(transaction);

            // Add amount to receiver's account
            receiverAccount.Balance += transferModel.Amount;
            await _accountRepository.UpdateAccountAsync(receiverAccount);
           
            return Ok(new { message = "Funds transferred successfully." });
        }

    }
}
