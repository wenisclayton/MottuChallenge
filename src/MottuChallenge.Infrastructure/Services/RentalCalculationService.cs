using MottuChallenge.Domain.Entities;
using MottuChallenge.Domain.Enums;

namespace MottuChallenge.Infrastructure.Services
{
    public interface IRentalCalculationStrategy
    {
        decimal CalculateTotal(Rental rental, DateTime returnDate);
    }

    public class EarlyReturnStrategy : IRentalCalculationStrategy
    {
        public decimal CalculateTotal(Rental rental, DateTime returnDate)
        {
            var daysUsed = (returnDate - rental.StartDate).Days;
            var totalDays = (rental.ExpectedEndDate - rental.StartDate).Days;
            var unusedDays = totalDays - daysUsed;
            
            var baseCost = daysUsed * rental.DailyRate;
            var penaltyRate = rental.Plan switch
            {
                RentalPlan.SevenDays => 0.20m,
                RentalPlan.FifteenDays => 0.40m,
                _ => 0m
            };
            
            var penalty = unusedDays * rental.DailyRate * penaltyRate;
            return baseCost + penalty;
        }
    }

    public class LateReturnStrategy : IRentalCalculationStrategy
    {
        public decimal CalculateTotal(Rental rental, DateTime returnDate)
        {
            var totalDays = (rental.ExpectedEndDate - rental.StartDate).Days;
            var actualDays = (returnDate - rental.StartDate).Days;
            var lateDays = actualDays - totalDays;
            
            var baseCost = totalDays * rental.DailyRate;
            var lateFee = lateDays * 50.00m; // R$ 50,00 por dia adicional
            
            return baseCost + lateFee;
        }
    }

    public class OnTimeReturnStrategy : IRentalCalculationStrategy
    {
        public decimal CalculateTotal(Rental rental, DateTime returnDate)
        {
            var daysUsed = (returnDate - rental.StartDate).Days;
            return daysUsed * rental.DailyRate;
        }
    }

    public class RentalCalculationService
    {
        public decimal CalculateRentalCost(Rental rental, DateTime returnDate)
        {
            IRentalCalculationStrategy strategy = returnDate.Date switch
            {
                var date when date < rental.ExpectedEndDate.Date => new EarlyReturnStrategy(),
                var date when date > rental.ExpectedEndDate.Date => new LateReturnStrategy(),
                _ => new OnTimeReturnStrategy()
            };

            return strategy.CalculateTotal(rental, returnDate);
        }

        public static decimal GetDailyRateForPlan(RentalPlan plan)
        {
            return plan switch
            {
                RentalPlan.SevenDays => 30.00m,
                RentalPlan.FifteenDays => 28.00m,
                RentalPlan.ThirtyDays => 22.00m,
                RentalPlan.FortyFiveDays => 20.00m,
                RentalPlan.FiftyDays => 18.00m,
                _ => throw new ArgumentException($"Invalid rental plan: {plan}")
            };
        }

        public static int GetDaysForPlan(RentalPlan plan)
        {
            return plan switch
            {
                RentalPlan.SevenDays => 7,
                RentalPlan.FifteenDays => 15,
                RentalPlan.ThirtyDays => 30,
                RentalPlan.FortyFiveDays => 45,
                RentalPlan.FiftyDays => 50,
                _ => throw new ArgumentException($"Invalid rental plan: {plan}")
            };
        }
    }
}

