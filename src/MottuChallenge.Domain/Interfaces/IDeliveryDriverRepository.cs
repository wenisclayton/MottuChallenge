using System.Threading.Tasks;
using MottuChallenge.Domain.Entities;

namespace MottuChallenge.Domain.Interfaces
{
    public interface IDeliveryDriverRepository : IRepository<DeliveryDriver>
    {
        Task<bool> CnpjExistsAsync(string cnpj);
        Task<bool> DriverLicenseNumberExistsAsync(string driverLicenseNumber);
    }
}

