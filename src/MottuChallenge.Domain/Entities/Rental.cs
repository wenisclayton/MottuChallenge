using System;
using MottuChallenge.Domain.Enums;
using MottuChallenge.Domain.Exceptions;

namespace MottuChallenge.Domain.Entities
{
    public class Rental : BaseEntity
    {
        public Guid MotorcycleId { get; private set; }
        public Guid DeliveryDriverId { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public DateTime ExpectedEndDate { get; private set; }
        public RentalPlan Plan { get; private set; }
        public decimal DailyRate { get; private set; }
        public DateTime? ReturnDate { get; private set; }
        public decimal? TotalCost { get; private set; }

        // Navigation properties
        public virtual Motorcycle Motorcycle { get; private set; }
        public virtual DeliveryDriver DeliveryDriver { get; private set; }

        protected Rental() { }

        public Rental(
            Guid motorcycleId, 
            Guid deliveryDriverId, 
            RentalPlan plan, 
            DateTime startDate) : this()
        {
            ValidateIds(motorcycleId, deliveryDriverId);
            ValidatePlan(plan);
            ValidateStartDate(startDate);

            MotorcycleId = motorcycleId;
            DeliveryDriverId = deliveryDriverId;
            Plan = plan;
            StartDate = startDate;
            DailyRate = GetDailyRateForPlan(plan);
            
            var planDays = GetPlanDays(plan);
            EndDate = startDate.AddDays(planDays);
            ExpectedEndDate = EndDate;
        }

        public decimal CalculateReturnCost(DateTime returnDate)
        {
            ValidateReturnDate(returnDate);

            var totalDays = (int)(returnDate - StartDate).TotalDays;
            var planDays = GetPlanDays(Plan);
            var baseCost = planDays * DailyRate;

            if (returnDate < ExpectedEndDate)
            {
                // Early return - apply penalty
                var unusedDays = (int)(ExpectedEndDate - returnDate).TotalDays;
                var penaltyRate = GetPenaltyRate(Plan);
                var penalty = unusedDays * DailyRate * penaltyRate;
                return baseCost + penalty;
            }
            else if (returnDate > ExpectedEndDate)
            {
                // Late return - additional daily fee
                var extraDays = (int)(returnDate - ExpectedEndDate).TotalDays;
                var extraCost = extraDays * 50.00m; // R$ 50.00 per extra day
                return baseCost + extraCost;
            }

            return baseCost;
        }

        public void CompleteReturn(DateTime returnDate)
        {
            if (ReturnDate.HasValue)
                throw new DomainException("Rental has already been returned");

            ReturnDate = returnDate;
            TotalCost = CalculateReturnCost(returnDate);
            UpdateTimestamp();
        }

        private static void ValidateIds(Guid motorcycleId, Guid deliveryDriverId)
        {
            if (motorcycleId == Guid.Empty)
                throw new DomainException("Motorcycle ID cannot be empty");
            
            if (deliveryDriverId == Guid.Empty)
                throw new DomainException("Delivery driver ID cannot be empty");
        }

        private static void ValidatePlan(RentalPlan plan)
        {
            if (!Enum.IsDefined(typeof(RentalPlan), plan))
                throw new DomainException("Invalid rental plan");
        }

        private static void ValidateStartDate(DateTime startDate)
        {
            if (startDate.Date <= DateTime.Now.Date)
                throw new DomainException("Start date must be at least tomorrow");
        }

        private static void ValidateReturnDate(DateTime returnDate)
        {
            if (returnDate.Date < DateTime.Now.Date)
                throw new DomainException("Return date cannot be in the past");
        }

        private static decimal GetDailyRateForPlan(RentalPlan plan)
        {
            return plan switch
            {
                RentalPlan.SevenDays => 30.00m,
                RentalPlan.FifteenDays => 28.00m,
                RentalPlan.ThirtyDays => 22.00m,
                RentalPlan.FortyFiveDays => 20.00m,
                RentalPlan.FiftyDays => 18.00m,
                _ => throw new DomainException("Invalid rental plan")
            };
        }

        private static int GetPlanDays(RentalPlan plan)
        {
            return plan switch
            {
                RentalPlan.SevenDays => 7,
                RentalPlan.FifteenDays => 15,
                RentalPlan.ThirtyDays => 30,
                RentalPlan.FortyFiveDays => 45,
                RentalPlan.FiftyDays => 50,
                _ => throw new DomainException("Invalid rental plan")
            };
        }

        private static decimal GetPenaltyRate(RentalPlan plan)
        {
            return plan switch
            {
                RentalPlan.SevenDays => 0.20m, // 20%
                RentalPlan.FifteenDays => 0.40m, // 40%
                _ => 0.00m // No penalty for other plans
            };
        }
    }
}

