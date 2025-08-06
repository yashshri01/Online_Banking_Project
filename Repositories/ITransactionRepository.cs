using OnlineBankingFinal.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Repositories
{
    public interface ITransactionRepository
    {
        Task<IEnumerable<Transaction>> GetAllTransactionsAsync();
        Task<Transaction> GetTransactionByIdAsync(int transactionId);
        Task AddTransactionAsync(Transaction transaction);
        Task DeleteTransactionAsync(int transactionId);
        Task<IEnumerable<Transaction>> GetTransactionsByAccountNumberAsync(int accountNumber);  // New method

    }
}
