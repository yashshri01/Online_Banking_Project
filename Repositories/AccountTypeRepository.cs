using Microsoft.EntityFrameworkCore;
using OnlineBankingFinal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Repositories
{
    public class AccountTypeRepository : IAccountTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get Account Type by ID
        public async Task<AccountType> GetAccountTypeByIdAsync(int accountTypeId)
        {
            // Find the AccountType by its ID
            return await _context.AccountTypes
                                 .FirstOrDefaultAsync(at => at.AccountTypeID == accountTypeId);
        }

        // Get all Account Types
        public async Task<IEnumerable<AccountType>> GetAllAccountTypesAsync()
        {
            // Get all AccountTypes from the database
            return await _context.AccountTypes.ToListAsync();
        }

        // Add a new Account Type
        public async Task AddAccountTypeAsync(AccountType accountType)
        {
            // Add a new AccountType to the context
            await _context.AccountTypes.AddAsync(accountType);
            // Save changes to the database
            await _context.SaveChangesAsync();
        }

        // Update an existing Account Type
        public async Task UpdateAccountTypeAsync(AccountType accountType)
        {
            // Update the AccountType in the context
            _context.AccountTypes.Update(accountType);
            // Save changes to the database
            await _context.SaveChangesAsync();
        }

        // Delete an Account Type by ID
        public async Task DeleteAccountTypeAsync(int accountTypeId)
        {
            // Find the AccountType by its ID
            var accountType = await _context.AccountTypes.FindAsync(accountTypeId);
            if (accountType != null)
            {
                // Remove the AccountType from the context
                _context.AccountTypes.Remove(accountType);
                // Save changes to the database
                await _context.SaveChangesAsync();
            }
        }
    }
}
