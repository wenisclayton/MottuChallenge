using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MottuChallenge.Domain.Entities;
using MottuChallenge.Domain.Interfaces;
using MottuChallenge.Infrastructure.Data;

namespace MottuChallenge.Infrastructure.Repositories
{
    public class MotorcycleRepository : Repository<Motorcycle>, IMotorcycleRepository
    {
        public MotorcycleRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Motorcycle>> GetByLicensePlateAsync(string licensePlate)
        {
            return await _dbSet
                .Where(m => m.LicensePlate.Contains(licensePlate))
                .ToListAsync();
        }

        public async Task<bool> LicensePlateExistsAsync(string licensePlate)
        {
            return await _dbSet.AnyAsync(m => m.LicensePlate == licensePlate);
        }

        public async Task<IEnumerable<Motorcycle>> GetAvailableMotorcyclesAsync()
        {
            return await _dbSet
                .Where(m => m.IsAvailable)
                .ToListAsync();
        }

        public override async Task<Motorcycle> GetByIdAsync(System.Guid id)
        {
            return await _dbSet
                .Include(m => m.Rentals)
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}

