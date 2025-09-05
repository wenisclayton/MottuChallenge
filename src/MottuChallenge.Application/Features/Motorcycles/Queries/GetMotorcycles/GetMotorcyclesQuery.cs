using System.Collections.Generic;
using MottuChallenge.Application.Common;
using MottuChallenge.Application.DTOs;

namespace MottuChallenge.Application.Features.Motorcycles.Queries.GetMotorcycles
{
    public class GetMotorcyclesQuery : IQuery<IEnumerable<MotorcycleDto>>
    {
        public string LicensePlate { get; set; }
    }
}

