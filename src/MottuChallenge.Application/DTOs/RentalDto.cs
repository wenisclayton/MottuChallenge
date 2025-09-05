using System;
using MottuChallenge.Domain.Enums;

namespace MottuChallenge.Application.DTOs
{
    public class RentalDto
    {
        public Guid Id { get; set; }
        public Guid MotorcycleId { get; set; }
        public Guid DeliveryDriverId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime ExpectedEndDate { get; set; }
        public RentalPlan Plan { get; set; }
        public decimal DailyRate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal? TotalCost { get; set; }
    }
}

