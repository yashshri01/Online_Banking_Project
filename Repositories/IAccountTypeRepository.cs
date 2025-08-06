using OnlineBankingFinal.Models;

namespace OnlineBankingFinal.Repositories
{
    public interface IAccountTypeRepository
    {
        Task<AccountType> GetAccountTypeByIdAsync(int accountTypeId);
        Task<IEnumerable<AccountType>> GetAllAccountTypesAsync();
        Task AddAccountTypeAsync(AccountType accountType);
        Task UpdateAccountTypeAsync(AccountType accountType);
        Task DeleteAccountTypeAsync(int accountTypeId);
    }
}
