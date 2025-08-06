using OnlineBankingFinal.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Repositories
{
    public interface IAdminRepository
    {
        Task<IEnumerable<Admin>> GetAllAdminsAsync();
        Task<Admin> GetAdminByIdAsync(int adminId);
        Task AddAdminAsync(Admin admin);
        Task UpdateAdminAsync(Admin admin);
        Task DeleteAdminAsync(int adminId);
        Task<Admin> GetAdminByEmailAsync(string email);
    }
}
