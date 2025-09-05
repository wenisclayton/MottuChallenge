using System;
using System.Collections.Generic;
using MottuChallenge.Domain.Exceptions;

namespace MottuChallenge.Domain.Entities
{
    public class Motorcycle : BaseEntity
    {
        public string Identifier { get; private set; }
        public int Year { get; private set; }
        public string Model { get; private set; }
        public string LicensePlate { get; private set; }
        public bool IsAvailable { get; private set; }

        // Navigation properties
        public virtual ICollection<Rental> Rentals { get; private set; }

        protected Motorcycle() 
        {
            Rentals = new List<Rental>();
        }

        public Motorcycle(string identifier, int year, string model, string licensePlate) : this()
        {
            ValidateIdentifier(identifier);
            ValidateYear(year);
            ValidateModel(model);
            ValidateLicensePlate(licensePlate);

            Identifier = identifier;
            Year = year;
            Model = model;
            LicensePlate = licensePlate;
            IsAvailable = true;
        }

        public void UpdateLicensePlate(string newLicensePlate)
        {
            ValidateLicensePlate(newLicensePlate);
            LicensePlate = newLicensePlate;
            UpdateTimestamp();
        }

        public void SetUnavailable()
        {
            IsAvailable = false;
            UpdateTimestamp();
        }

        public void SetAvailable()
        {
            IsAvailable = true;
            UpdateTimestamp();
        }

        public bool CanBeDeleted()
        {
            return Rentals?.Count == 0;
        }

        private static void ValidateIdentifier(string identifier)
        {
            if (string.IsNullOrWhiteSpace(identifier))
                throw new DomainException("Motorcycle identifier cannot be empty");
        }

        private static void ValidateYear(int year)
        {
            var currentYear = DateTime.Now.Year;
            if (year < 1900 || year > currentYear + 1)
                throw new DomainException($"Motorcycle year must be between 1900 and {currentYear + 1}");
        }

        private static void ValidateModel(string model)
        {
            if (string.IsNullOrWhiteSpace(model))
                throw new DomainException("Motorcycle model cannot be empty");
        }

        private static void ValidateLicensePlate(string licensePlate)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
                throw new DomainException("License plate cannot be empty");
            
            // Brazilian license plate format validation (ABC-1234 or ABC1D23)
            if (licensePlate.Length < 7 || licensePlate.Length > 8)
                throw new DomainException("License plate must have a valid format");
        }
    }
}

