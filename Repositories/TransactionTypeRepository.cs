using Microsoft.EntityFrameworkCore;
using OnlineBankingFinal.Models;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Repositories
{
    public class TransactionTypeRepository : ITransactionTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public TransactionTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TransactionType> GetTransactionTypeByIdAsync(int transactionTypeID)
        {
            return await _context.TransactionTypes
                                 .FirstOrDefaultAsync(t => t.TransactionTypeID == transactionTypeID);
        }
    }
}
