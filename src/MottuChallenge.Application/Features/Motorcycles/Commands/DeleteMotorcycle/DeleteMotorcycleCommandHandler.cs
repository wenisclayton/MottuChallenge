using System.Threading;
using System.Threading.Tasks;
using MottuChallenge.Application.Common;
using MottuChallenge.Domain.Exceptions;
using MottuChallenge.Domain.Interfaces;

namespace MottuChallenge.Application.Features.Motorcycles.Commands.DeleteMotorcycle
{
    public class DeleteMotorcycleCommandHandler : ICommandHandler<DeleteMotorcycleCommand>
    {
        private readonly IMotorcycleRepository _motorcycleRepository;

        public DeleteMotorcycleCommandHandler(IMotorcycleRepository motorcycleRepository)
        {
            _motorcycleRepository = motorcycleRepository;
        }

        public async Task Handle(DeleteMotorcycleCommand request, CancellationToken cancellationToken)
        {
            // Get motorcycle
            var motorcycle = await _motorcycleRepository.GetByIdAsync(request.MotorcycleId);
            if (motorcycle == null)
            {
                throw new DomainException("Motorcycle not found");
            }

            // Check if motorcycle can be deleted
            if (!motorcycle.CanBeDeleted())
            {
                throw new DomainException("Cannot delete motorcycle with existing rentals");
            }

            // Delete motorcycle
            await _motorcycleRepository.DeleteAsync(motorcycle);
        }
    }
}

