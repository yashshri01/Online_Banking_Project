using OnlineBankingFinal.Models;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Repositories
{
    public interface ITransactionTypeRepository
    {
        Task<TransactionType> GetTransactionTypeByIdAsync(int transactionTypeID);
    }
}
