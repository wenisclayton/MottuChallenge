using System;
using System.Collections.Generic;
using MottuChallenge.Domain.Enums;
using MottuChallenge.Domain.Exceptions;

namespace MottuChallenge.Domain.Entities
{
    public class DeliveryDriver : BaseEntity
    {
        public string Identifier { get; private set; }
        public string Name { get; private set; }
        public string Cnpj { get; private set; }
        public DateTime BirthDate { get; private set; }
        public string DriverLicenseNumber { get; private set; }
        public DriverLicenseType DriverLicenseType { get; private set; }
        public string DriverLicenseImagePath { get; private set; }

        // Navigation properties
        public virtual ICollection<Rental> Rentals { get; private set; }

        protected DeliveryDriver() 
        {
            Rentals = new List<Rental>();
        }

        public DeliveryDriver(
            string identifier, 
            string name, 
            string cnpj, 
            DateTime birthDate, 
            string driverLicenseNumber, 
            DriverLicenseType driverLicenseType) : this()
        {
            ValidateIdentifier(identifier);
            ValidateName(name);
            ValidateCnpj(cnpj);
            ValidateBirthDate(birthDate);
            ValidateDriverLicenseNumber(driverLicenseNumber);
            ValidateDriverLicenseType(driverLicenseType);

            Identifier = identifier;
            Name = name;
            Cnpj = cnpj;
            BirthDate = birthDate;
            DriverLicenseNumber = driverLicenseNumber;
            DriverLicenseType = driverLicenseType;
        }

        public void UpdateDriverLicenseImage(string imagePath)
        {
            ValidateImagePath(imagePath);
            DriverLicenseImagePath = imagePath;
            UpdateTimestamp();
        }

        public bool CanRentMotorcycle()
        {
            return DriverLicenseType == DriverLicenseType.A || 
                   DriverLicenseType == DriverLicenseType.AB;
        }

        private static void ValidateIdentifier(string identifier)
        {
            if (string.IsNullOrWhiteSpace(identifier))
                throw new DomainException("Driver identifier cannot be empty");
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Driver name cannot be empty");
        }

        private static void ValidateCnpj(string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj))
                throw new DomainException("CNPJ cannot be empty");
            
            // Remove non-numeric characters
            var cleanCnpj = cnpj.Replace(".", "").Replace("/", "").Replace("-", "");
            
            if (cleanCnpj.Length != 14)
                throw new DomainException("CNPJ must have 14 digits");
        }

        private static void ValidateBirthDate(DateTime birthDate)
        {
            var age = DateTime.Now.Year - birthDate.Year;
            if (birthDate > DateTime.Now.AddYears(-age)) age--;
            
            if (age < 18)
                throw new DomainException("Driver must be at least 18 years old");
        }

        private static void ValidateDriverLicenseNumber(string driverLicenseNumber)
        {
            if (string.IsNullOrWhiteSpace(driverLicenseNumber))
                throw new DomainException("Driver license number cannot be empty");
        }

        private static void ValidateDriverLicenseType(DriverLicenseType driverLicenseType)
        {
            if (!Enum.IsDefined(typeof(DriverLicenseType), driverLicenseType))
                throw new DomainException("Invalid driver license type");
        }

        private static void ValidateImagePath(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                throw new DomainException("Image path cannot be empty");
            
            var extension = System.IO.Path.GetExtension(imagePath).ToLowerInvariant();
            if (extension != ".png" && extension != ".bmp")
                throw new DomainException("Image must be in PNG or BMP format");
        }
    }
}

