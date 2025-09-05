using System.Threading;
using System.Threading.Tasks;
using MottuChallenge.Application.Common;
using MottuChallenge.Application.DTOs;
using MottuChallenge.Domain.Exceptions;
using MottuChallenge.Domain.Interfaces;

namespace MottuChallenge.Application.Features.Motorcycles.Queries.GetMotorcycleById
{
    public class GetMotorcycleByIdQueryHandler : IQueryHandler<GetMotorcycleByIdQuery, MotorcycleDto>
    {
        private readonly IMotorcycleRepository _motorcycleRepository;

        public GetMotorcycleByIdQueryHandler(IMotorcycleRepository motorcycleRepository)
        {
            _motorcycleRepository = motorcycleRepository;
        }

        public async Task<MotorcycleDto> Handle(GetMotorcycleByIdQuery request, CancellationToken cancellationToken)
        {
            var motorcycle = await _motorcycleRepository.GetByIdAsync(request.MotorcycleId);
            if (motorcycle == null)
            {
                throw new DomainException("Motorcycle not found");
            }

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

