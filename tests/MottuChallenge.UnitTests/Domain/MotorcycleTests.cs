using MottuChallenge.Domain.Entities;
using MottuChallenge.Domain.Exceptions;

namespace MottuChallenge.UnitTests.Domain
{
    public class MotorcycleTests
    {
        [Fact]
        public void Motorcycle_Should_Create_Valid_Instance()
        {
            // Arrange & Act
            var motorcycle = new Motorcycle("MOTO-001", 2024, "Honda CG", "ABC-1234");
            
            // Assert
            Assert.Equal("MOTO-001", motorcycle.Identifier);
            Assert.Equal(2024, motorcycle.Year);
            Assert.Equal("Honda CG", motorcycle.Model);
            Assert.Equal("ABC-1234", motorcycle.LicensePlate);
            Assert.True(motorcycle.IsAvailable);
            Assert.True(motorcycle.CreatedAt <= DateTime.UtcNow);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("   ")]
        public void Motorcycle_Should_Throw_Exception_For_Invalid_Identifier(string invalidIdentifier)
        {
            // Arrange, Act & Assert
            Assert.Throws<DomainException>(() => 
                new Motorcycle(invalidIdentifier, 2024, "Honda CG", "ABC-1234"));
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("   ")]
        public void Motorcycle_Should_Throw_Exception_For_Invalid_LicensePlate(string invalidLicensePlate)
        {
            // Arrange, Act & Assert
            Assert.Throws<DomainException>(() => 
                new Motorcycle("MOTO-001", 2024, "Honda CG", invalidLicensePlate));
        }

        [Theory]
        [InlineData(1899)]
        [InlineData(2101)]
        public void Motorcycle_Should_Throw_Exception_For_Invalid_Year(int invalidYear)
        {
            // Arrange, Act & Assert
            Assert.Throws<DomainException>(() => 
                new Motorcycle("MOTO-001", invalidYear, "Honda CG", "ABC-1234"));
        }

        [Fact]
        public void Motorcycle_Should_Update_LicensePlate_Successfully()
        {
            // Arrange
            var motorcycle = new Motorcycle("MOTO-001", 2024, "Honda CG", "ABC-1234");
            var newLicensePlate = "XYZ-9876";
            
            // Act
            motorcycle.UpdateLicensePlate(newLicensePlate);
            
            // Assert
            Assert.Equal(newLicensePlate, motorcycle.LicensePlate);
        }

        [Fact]
        public void Motorcycle_Should_Set_Unavailable_When_Rented()
        {
            // Arrange
            var motorcycle = new Motorcycle("MOTO-001", 2024, "Honda CG", "ABC-1234");
            
            // Act
            motorcycle.SetUnavailable();
            
            // Assert
            Assert.False(motorcycle.IsAvailable);
        }

        [Fact]
        public void Motorcycle_Should_Set_Available_When_Returned()
        {
            // Arrange
            var motorcycle = new Motorcycle("MOTO-001", 2024, "Honda CG", "ABC-1234");
            motorcycle.SetUnavailable();
            
            // Act
            motorcycle.SetAvailable();
            
            // Assert
            Assert.True(motorcycle.IsAvailable);
        }
    }
}

