using System.Threading;
using System.Threading.Tasks;
using MottuChallenge.Application.Common;
using MottuChallenge.Application.DTOs;
using MottuChallenge.Domain.Entities;
using MottuChallenge.Domain.Events;
using MottuChallenge.Domain.Exceptions;
using MottuChallenge.Domain.Interfaces;

namespace MottuChallenge.Application.Features.Motorcycles.Commands.CreateMotorcycle
{
    public class CreateMotorcycleCommandHandler : ICommandHandler<CreateMotorcycleCommand, MotorcycleDto>
    {
        private readonly IMotorcycleRepository _motorcycleRepository;
        private readonly IEventPublisher _eventPublisher;

        public CreateMotorcycleCommandHandler(
            IMotorcycleRepository motorcycleRepository,
            IEventPublisher eventPublisher)
        {
            _motorcycleRepository = motorcycleRepository;
            _eventPublisher = eventPublisher;
        }

        public async Task<MotorcycleDto> Handle(CreateMotorcycleCommand request, CancellationToken cancellationToken)
        {
            // Check if license plate already exists
            if (await _motorcycleRepository.LicensePlateExistsAsync(request.LicensePlate))
            {
                throw new DomainException("License plate already exists");
            }

            // Create motorcycle entity
            var motorcycle = new Motorcycle(
                request.Identifier,
                request.Year,
                request.Model,
                request.LicensePlate);

            // Save to repository
            await _motorcycleRepository.AddAsync(motorcycle);

            // Publish domain event
            var motorcycleRegisteredEvent = new MotorcycleRegisteredEvent(
                motorcycle.Id,
                motorcycle.Identifier,
                motorcycle.Year,
                motorcycle.Model,
                motorcycle.LicensePlate);

            await _eventPublisher.PublishAsync(motorcycleRegisteredEvent);

            // Return DTO
            return new MotorcycleDto
            {
                Id = motorcycle.Id,
                Identifier = motorcycle.Identifier,
                Year = motorcycle.Year,
                Model = motorcycle.Model,
                LicensePlate = motorcycle.LicensePlate,
                IsAvailable = motorcycle.IsAvailable
            };
        }
    }
}

