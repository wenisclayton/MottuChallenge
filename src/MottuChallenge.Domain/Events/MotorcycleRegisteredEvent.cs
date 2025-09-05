using System;

namespace MottuChallenge.Domain.Events
{
    public class MotorcycleRegisteredEvent : IDomainEvent
    {
        public Guid Id { get; }
        public DateTime OccurredOn { get; }
        public Guid MotorcycleId { get; }
        public string Identifier { get; }
        public int Year { get; }
        public string Model { get; }
        public string LicensePlate { get; }

        public MotorcycleRegisteredEvent(
            Guid motorcycleId, 
            string identifier, 
            int year, 
            string model, 
            string licensePlate)
        {
            Id = Guid.NewGuid();
            OccurredOn = DateTime.UtcNow;
            MotorcycleId = motorcycleId;
            Identifier = identifier;
            Year = year;
            Model = model;
            LicensePlate = licensePlate;
        }
    }
}

