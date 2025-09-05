using System.Collections.Generic;
using System.Threading.Tasks;
using MottuChallenge.Domain.Entities;

namespace MottuChallenge.Domain.Interfaces
{
    public interface IMotorcycleRepository : IRepository<Motorcycle>
    {
        Task<IEnumerable<Motorcycle>> GetByLicensePlateAsync(string licensePlate);
        Task<bool> LicensePlateExistsAsync(string licensePlate);
        Task<IEnumerable<Motorcycle>> GetAvailableMotorcyclesAsync();
    }
}

