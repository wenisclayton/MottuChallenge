using System;
using MottuChallenge.Application.Common;
using MottuChallenge.Application.DTOs;
using MottuChallenge.Domain.Enums;

namespace MottuChallenge.Application.Features.Rentals.Commands.CreateRental
{
    public class CreateRentalCommand : ICommand<RentalDto>
    {
        public Guid MotorcycleId { get; set; }
        public Guid DeliveryDriverId { get; set; }
        public RentalPlan Plan { get; set; }
        public DateTime StartDate { get; set; }
    }
}

