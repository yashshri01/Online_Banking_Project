using Microsoft.EntityFrameworkCore;
using OnlineBankingFinal.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Fetch all accounts with account type info
        public async Task<IEnumerable<Account>> GetAllAccountsAsync()
        {
            return await _context.Accounts.Include(a => a.AccountType).ToListAsync();
        }

        // Fetch a single account by account number
        public async Task<Account> GetAccountByNumberAsync(int accountNumber)
        {
            return await _context.Accounts.Include(a => a.AccountType)
                                          .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);
        }

        // Add a new account (with IsApproved set to false initially)
        public async Task AddAccountAsync(Account account)
        {
            account.IsApproved = false;  // New accounts are not approved by default
            await _context.Accounts.AddAsync(account);
            await _context.SaveChangesAsync();
        }

        // Update account details
        public async Task UpdateAccountAsync(Account account)
        {
            _context.Accounts.Update(account);
            await _context.SaveChangesAsync();
        }

        // Delete account by account number
        public async Task DeleteAccountAsync(int accountNumber)
        {
            var account = await _context.Accounts.FindAsync(accountNumber);
            if (account != null)
            {
                _context.Accounts.Remove(account);
                await _context.SaveChangesAsync();
            }
        }

        // Approve account - set IsApproved to true
        public async Task ApproveAccountAsync(int accountNumber)
        {
            var account = await _context.Accounts.FindAsync(accountNumber);
            if (account != null)
            {
                account.IsApproved = true;
                await _context.SaveChangesAsync();
            }
        }

        // Deny account - set IsApproved to false
        public async Task DenyAccountAsync(int accountNumber)
        {
            var account = await _context.Accounts.FindAsync(accountNumber);
            if (account != null)
            {
                account.IsApproved = false;
                await _context.SaveChangesAsync();
            }
        }

        // OpenAccountAsync: Currently not implemented, you may handle user-related logic here if needed
        public bool OpenAccountAsync(User user)
        {
            throw new NotImplementedException();
        }
    }
}
