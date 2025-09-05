using System;
using MottuChallenge.Domain.Enums;

namespace MottuChallenge.Application.DTOs
{
    public class DeliveryDriverDto
    {
        public Guid Id { get; set; }
        public string Identifier { get; set; }
        public string Name { get; set; }
        public string Cnpj { get; set; }
        public DateTime BirthDate { get; set; }
        public string DriverLicenseNumber { get; set; }
        public DriverLicenseType DriverLicenseType { get; set; }
        public string DriverLicenseImagePath { get; set; }
    }
}

