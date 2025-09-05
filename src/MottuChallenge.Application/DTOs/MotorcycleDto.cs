using System;

namespace MottuChallenge.Application.DTOs
{
    public class MotorcycleDto
    {
        public Guid Id { get; set; }
        public string Identifier { get; set; }
        public int Year { get; set; }
        public string Model { get; set; }
        public string LicensePlate { get; set; }
        public bool IsAvailable { get; set; }
    }
}

