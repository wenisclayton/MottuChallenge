using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MottuChallenge.Application.Common;
using MottuChallenge.Application.DTOs;
using MottuChallenge.Domain.Interfaces;

namespace MottuChallenge.Application.Features.Motorcycles.Queries.GetMotorcycles
{
    public class GetMotorcyclesQueryHandler : IQueryHandler<GetMotorcyclesQuery, IEnumerable<MotorcycleDto>>
    {
        private readonly IMotorcycleRepository _motorcycleRepository;

        public GetMotorcyclesQueryHandler(IMotorcycleRepository motorcycleRepository)
        {
            _motorcycleRepository = motorcycleRepository;
        }

        public async Task<IEnumerable<MotorcycleDto>> Handle(GetMotorcyclesQuery request, CancellationToken cancellationToken)
        {
            var motorcycles = string.IsNullOrEmpty(request.LicensePlate)
                ? await _motorcycleRepository.GetAllAsync()
                : await _motorcycleRepository.GetByLicensePlateAsync(request.LicensePlate);

            return motorcycles.Select(m => new MotorcycleDto
            {
                Id = m.Id,
                Identifier = m.Identifier,
                Year = m.Year,
                Model = m.Model,
                LicensePlate = m.LicensePlate,
                IsAvailable = m.IsAvailable
            });
        }
    }
}

