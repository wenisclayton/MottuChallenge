using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MottuChallenge.Domain.Entities;
using MottuChallenge.Domain.Interfaces;
using MottuChallenge.Infrastructure.Data;

namespace MottuChallenge.Infrastructure.Repositories
{
    public class DeliveryDriverRepository : Repository<DeliveryDriver>, IDeliveryDriverRepository
    {
        public DeliveryDriverRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> CnpjExistsAsync(string cnpj)
        {
            return await _dbSet.AnyAsync(d => d.Cnpj == cnpj);
        }

        public async Task<bool> DriverLicenseNumberExistsAsync(string driverLicenseNumber)
        {
            return await _dbSet.AnyAsync(d => d.DriverLicenseNumber == driverLicenseNumber);
        }

        public override async Task<DeliveryDriver> GetByIdAsync(System.Guid id)
        {
            return await _dbSet
                .Include(d => d.Rentals)
                .FirstOrDefaultAsync(d => d.Id == id);
        }
    }
}

