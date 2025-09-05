using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MottuChallenge.Domain.Entities;
using MottuChallenge.Domain.Interfaces;
using MottuChallenge.Infrastructure.Data;

namespace MottuChallenge.Infrastructure.Repositories
{
    public class RentalRepository : Repository<Rental>, IRentalRepository
    {
        public RentalRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Rental>> GetActiveRentalsByDriverAsync(Guid driverId)
        {
            return await _dbSet
                .Where(r => r.DeliveryDriverId == driverId && r.ReturnDate == null)
                .Include(r => r.Motorcycle)
                .Include(r => r.DeliveryDriver)
                .ToListAsync();
        }

        public async Task<IEnumerable<Rental>> GetRentalsByMotorcycleAsync(Guid motorcycleId)
        {
            return await _dbSet
                .Where(r => r.MotorcycleId == motorcycleId)
                .Include(r => r.Motorcycle)
                .Include(r => r.DeliveryDriver)
                .ToListAsync();
        }

        public async Task<bool> HasActiveRentalAsync(Guid motorcycleId)
        {
            return await _dbSet
                .AnyAsync(r => r.MotorcycleId == motorcycleId && r.ReturnDate == null);
        }

        public override async Task<Rental> GetByIdAsync(Guid id)
        {
            return await _dbSet
                .Include(r => r.Motorcycle)
                .Include(r => r.DeliveryDriver)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
    }
}

