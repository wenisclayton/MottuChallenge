using System;
using MottuChallenge.Application.Common;
using MottuChallenge.Application.DTOs;
using MottuChallenge.Domain.Enums;

namespace MottuChallenge.Application.Features.DeliveryDrivers.Commands.CreateDeliveryDriver
{
    public class CreateDeliveryDriverCommand : ICommand<DeliveryDriverDto>
    {
        public string Identifier { get; set; }
        public string Name { get; set; }
        public string Cnpj { get; set; }
        public DateTime BirthDate { get; set; }
        public string DriverLicenseNumber { get; set; }
        public DriverLicenseType DriverLicenseType { get; set; }
    }
}

