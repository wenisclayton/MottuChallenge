using System;
using MottuChallenge.Application.Common;

namespace MottuChallenge.Application.Features.Motorcycles.Commands.UpdateLicensePlate
{
    public class UpdateLicensePlateCommand : ICommand
    {
        public Guid MotorcycleId { get; set; }
        public string NewLicensePlate { get; set; }
    }
}

