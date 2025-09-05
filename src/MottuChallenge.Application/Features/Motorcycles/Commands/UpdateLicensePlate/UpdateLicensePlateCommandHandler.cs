using System.Threading;
using System.Threading.Tasks;
using MottuChallenge.Application.Common;
using MottuChallenge.Domain.Exceptions;
using MottuChallenge.Domain.Interfaces;

namespace MottuChallenge.Application.Features.Motorcycles.Commands.UpdateLicensePlate
{
    public class UpdateLicensePlateCommandHandler : ICommandHandler<UpdateLicensePlateCommand>
    {
        private readonly IMotorcycleRepository _motorcycleRepository;

        public UpdateLicensePlateCommandHandler(IMotorcycleRepository motorcycleRepository)
        {
            _motorcycleRepository = motorcycleRepository;
        }

        public async Task Handle(UpdateLicensePlateCommand request, CancellationToken cancellationToken)
        {
            // Get motorcycle
            var motorcycle = await _motorcycleRepository.GetByIdAsync(request.MotorcycleId);
            if (motorcycle == null)
            {
                throw new DomainException("Motorcycle not found");
            }

            // Check if new license plate already exists
            if (await _motorcycleRepository.LicensePlateExistsAsync(request.NewLicensePlate))
            {
                throw new DomainException("License plate already exists");
            }

            // Update license plate
            motorcycle.UpdateLicensePlate(request.NewLicensePlate);

            // Save changes
            await _motorcycleRepository.UpdateAsync(motorcycle);
        }
    }
}

