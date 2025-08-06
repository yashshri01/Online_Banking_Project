using OnlineBankingFinal.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Repositories
{
    public interface IBeneficiaryRepository
    {
        Task<IEnumerable<Beneficiary>> GetAllBeneficiariesAsync();
        Task<Beneficiary> GetBeneficiaryByIdAsync(int beneficiaryId);
         Task<List<Beneficiary>> GetBeneficiariesByUserIdAsync(int userId);
        Task AddBeneficiaryAsync(Beneficiary beneficiary);
        Task UpdateBeneficiaryAsync(Beneficiary beneficiary);
        Task DeleteBeneficiaryAsync(int beneficiaryId);
    }
}
