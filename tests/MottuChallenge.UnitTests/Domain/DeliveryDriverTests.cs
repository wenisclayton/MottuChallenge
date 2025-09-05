using MottuChallenge.Domain.Entities;
using MottuChallenge.Domain.Enums;
using MottuChallenge.Domain.Exceptions;

namespace MottuChallenge.UnitTests.Domain
{
    public class DeliveryDriverTests
    {
        [Fact]
        public void DeliveryDriver_Should_Create_Valid_Instance()
        {
            // Arrange & Act
            var driver = new DeliveryDriver(
                "DRIVER-001",
                "João Silva",
                "12345678901234",
                new DateTime(1990, 5, 15),
                "12345678901",
                DriverLicenseType.A);
            
            // Assert
            Assert.Equal("DRIVER-001", driver.Identifier);
            Assert.Equal("João Silva", driver.Name);
            Assert.Equal("12345678901234", driver.Cnpj);
            Assert.Equal(new DateTime(1990, 5, 15), driver.BirthDate);
            Assert.Equal("12345678901", driver.DriverLicenseNumber);
            Assert.Equal(DriverLicenseType.A, driver.DriverLicenseType);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("   ")]
        public void DeliveryDriver_Should_Throw_Exception_For_Invalid_Name(string invalidName)
        {
            // Arrange, Act & Assert
            Assert.Throws<DomainException>(() => 
                new DeliveryDriver(
                    "DRIVER-001",
                    invalidName,
                    "12345678901234",
                    new DateTime(1990, 5, 15),
                    "12345678901",
                    DriverLicenseType.A));
        }

        [Theory]
        [InlineData("123")]
        [InlineData("123456789012345")]
        [InlineData("")]
        public void DeliveryDriver_Should_Throw_Exception_For_Invalid_Cnpj(string invalidCnpj)
        {
            // Arrange, Act & Assert
            Assert.Throws<DomainException>(() => 
                new DeliveryDriver(
                    "DRIVER-001",
                    "João Silva",
                    invalidCnpj,
                    new DateTime(1990, 5, 15),
                    "12345678901",
                    DriverLicenseType.A));
        }

        [Fact]
        public void DeliveryDriver_Should_Throw_Exception_For_Future_BirthDate()
        {
            // Arrange
            var futureBirthDate = DateTime.UtcNow.AddDays(1);
            
            // Act & Assert
            Assert.Throws<DomainException>(() => 
                new DeliveryDriver(
                    "DRIVER-001",
                    "João Silva",
                    "12345678901234",
                    futureBirthDate,
                    "12345678901",
                    DriverLicenseType.A));
        }

        [Fact]
        public void DeliveryDriver_Should_Update_DriverLicenseImage_Successfully()
        {
            // Arrange
            var driver = new DeliveryDriver(
                "DRIVER-001",
                "João Silva",
                "12345678901234",
                new DateTime(1990, 5, 15),
                "12345678901",
                DriverLicenseType.A);
            
            var imagePath = "/uploads/driver-license-001.png";
            
            // Act
            driver.UpdateDriverLicenseImage(imagePath);
            
            // Assert
            Assert.Equal(imagePath, driver.DriverLicenseImagePath);
        }

        [Fact]
        public void DeliveryDriver_CanRentMotorcycle_Should_Return_True_For_CategoryA()
        {
            // Arrange
            var driver = new DeliveryDriver(
                "DRIVER-001",
                "João Silva",
                "12345678901234",
                new DateTime(1990, 5, 15),
                "12345678901",
                DriverLicenseType.A);
            
            // Act & Assert
            Assert.True(driver.CanRentMotorcycle());
        }

        [Fact]
        public void DeliveryDriver_CanRentMotorcycle_Should_Return_True_For_CategoryAB()
        {
            // Arrange
            var driver = new DeliveryDriver(
                "DRIVER-001",
                "João Silva",
                "12345678901234",
                new DateTime(1990, 5, 15),
                "12345678901",
                DriverLicenseType.AB);
            
            // Act & Assert
            Assert.True(driver.CanRentMotorcycle());
        }

        [Fact]
        public void DeliveryDriver_CanRentMotorcycle_Should_Return_False_For_CategoryB()
        {
            // Arrange
            var driver = new DeliveryDriver(
                "DRIVER-001",
                "João Silva",
                "12345678901234",
                new DateTime(1990, 5, 15),
                "12345678901",
                DriverLicenseType.B);
            
            // Act & Assert
            Assert.False(driver.CanRentMotorcycle());
        }
    }
}

