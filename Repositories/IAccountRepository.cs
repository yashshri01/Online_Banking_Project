using OnlineBankingFinal.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Repositories
{
    public interface IAccountRepository
    {
        Task<IEnumerable<Account>> GetAllAccountsAsync();
        Task<Account> GetAccountByNumberAsync(int accountNumber);
        Task AddAccountAsync(Account account);
        Task UpdateAccountAsync(Account account);
        Task DeleteAccountAsync(int accountNumber);
        
        

        Task ApproveAccountAsync(int accountNumber);  // Add approve method
        Task DenyAccountAsync(int accountNumber);     // Add deny method

        bool OpenAccountAsync(User user);  // It seems like this isn't implemented yet, you can handle this logic or remove it if unnecessary
    }
}
