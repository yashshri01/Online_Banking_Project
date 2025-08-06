using Microsoft.EntityFrameworkCore;
using OnlineBankingFinal.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnlineBankingFinal.Repositories
{
    public class BeneficiaryRepository : IBeneficiaryRepository
    {
        private readonly ApplicationDbContext _context;

        public BeneficiaryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Beneficiary>> GetAllBeneficiariesAsync()
        {
            return await _context.Beneficiaries
                .Include(b => b.AccountType)
                .ToListAsync();
        }

        public async Task<Beneficiary> GetBeneficiaryByIdAsync(int beneficiaryId)
        {
            return await _context.Beneficiaries
                .Include(b => b.AccountType)
                .FirstOrDefaultAsync(b => b.BeneficiaryID == beneficiaryId);
        }

        public async Task AddBeneficiaryAsync(Beneficiary beneficiary)
        {
            await _context.Beneficiaries.AddAsync(beneficiary);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBeneficiaryAsync(Beneficiary beneficiary)
        {
            _context.Beneficiaries.Update(beneficiary);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBeneficiaryAsync(int beneficiaryId)
        {
            var beneficiary = await _context.Beneficiaries.FindAsync(beneficiaryId);
            if (beneficiary != null)
            {
                _context.Beneficiaries.Remove(beneficiary);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Beneficiary>> GetBeneficiariesByUserIdAsync(int userId)
        {
            // Fetch all beneficiaries for the given userId, including their AccountType information
            var beneficiaries = await _context.Beneficiaries
                .Where(b => b.UserID == userId)  // Filter by UserID
                .Include(b => b.AccountType)     // Include related AccountType
                .ToListAsync();                  // Asynchronously get the list

            return beneficiaries;
        }
    }
}
