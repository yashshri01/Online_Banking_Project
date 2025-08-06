using Microsoft.EntityFrameworkCore;
using OnlineBankingFinal.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ApplicationDbContext _context;

        public TransactionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Transaction>> GetAllTransactionsAsync()
        {
            return await _context.Transactions
                .Include(t => t.TransactionType)
                .Include(t => t.Account)
                .ToListAsync();
        }

        public async Task<Transaction> GetTransactionByIdAsync(int transactionId)
        {
            return await _context.Transactions
                .Include(t => t.TransactionType)
                .Include(t => t.Account)
                .FirstOrDefaultAsync(t => t.TransactionID == transactionId);
        }

        public async Task AddTransactionAsync(Transaction transaction)
        {
            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsByAccountNumberAsync(int accountNumber)
        {
            return await _context.Transactions
                .Include(t => t.TransactionType)  // Include related TransactionType
                .Include(t => t.Account)          // Include related Account
                .Where(t => t.AccountNumber == accountNumber)  // Filter by AccountNumber
                .ToListAsync();
        }

        public async Task DeleteTransactionAsync(int transactionId)
        {
            var transaction = await _context.Transactions.FindAsync(transactionId);
            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
            }
        }
    }
}
