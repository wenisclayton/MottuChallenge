using System;

namespace MottuChallenge.Domain.Entities
{
    public class MotorcycleNotification : BaseEntity
    {
        public Guid MotorcycleId { get; private set; }
        public string MotorcycleIdentifier { get; private set; }
        public int MotorcycleYear { get; private set; }
        public string Message { get; private set; }
        public bool IsProcessed { get; private set; }

        protected MotorcycleNotification() { }

        public MotorcycleNotification(
            Guid motorcycleId, 
            string motorcycleIdentifier, 
            int motorcycleYear, 
            string message) : this()
        {
            MotorcycleId = motorcycleId;
            MotorcycleIdentifier = motorcycleIdentifier;
            MotorcycleYear = motorcycleYear;
            Message = message;
            IsProcessed = false;
        }

        public void MarkAsProcessed()
        {
            IsProcessed = true;
            UpdateTimestamp();
        }
    }
}

