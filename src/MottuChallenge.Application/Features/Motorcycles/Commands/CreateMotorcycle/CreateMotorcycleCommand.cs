using MottuChallenge.Application.Common;
using MottuChallenge.Application.DTOs;

namespace MottuChallenge.Application.Features.Motorcycles.Commands.CreateMotorcycle
{
    public class CreateMotorcycleCommand : ICommand<MotorcycleDto>
    {
        public string Identifier { get; set; }
        public int Year { get; set; }
        public string Model { get; set; }
        public string LicensePlate { get; set; }
    }
}

