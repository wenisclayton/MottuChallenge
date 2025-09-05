using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MottuChallenge.Domain.Entities;

namespace MottuChallenge.Domain.Interfaces
{
    public interface IRentalRepository : IRepository<Rental>
    {
        Task<IEnumerable<Rental>> GetActiveRentalsByDriverAsync(Guid driverId);
        Task<IEnumerable<Rental>> GetRentalsByMotorcycleAsync(Guid motorcycleId);
        Task<bool> HasActiveRentalAsync(Guid motorcycleId);
    }
}

