using System;
using MottuChallenge.Application.Common;
using MottuChallenge.Application.DTOs;

namespace MottuChallenge.Application.Features.Motorcycles.Queries.GetMotorcycleById
{
    public class GetMotorcycleByIdQuery : IQuery<MotorcycleDto>
    {
        public Guid MotorcycleId { get; set; }
    }
}

