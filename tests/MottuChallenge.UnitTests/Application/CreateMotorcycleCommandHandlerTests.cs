using Moq;
using MottuChallenge.Application.Features.Motorcycles.Commands.CreateMotorcycle;
using MottuChallenge.Domain.Entities;
using MottuChallenge.Domain.Events;
using MottuChallenge.Domain.Exceptions;
using MottuChallenge.Domain.Interfaces;

namespace MottuChallenge.UnitTests.Application
{
    public class CreateMotorcycleCommandHandlerTests
    {
        private readonly Mock<IMotorcycleRepository> _motorcycleRepositoryMock;
        private readonly Mock<IEventPublisher> _eventPublisherMock;
        private readonly CreateMotorcycleCommandHandler _handler;

        public CreateMotorcycleCommandHandlerTests()
        {
            _motorcycleRepositoryMock = new Mock<IMotorcycleRepository>();
            _eventPublisherMock = new Mock<IEventPublisher>();
            _handler = new CreateMotorcycleCommandHandler(_motorcycleRepositoryMock.Object, _eventPublisherMock.Object);
        }

        [Fact]
        public async Task Handle_Should_Create_Motorcycle_Successfully()
        {
            // Arrange
            var command = new CreateMotorcycleCommand
            {
                Identifier = "MOTO-001",
                Year = 2024,
                Model = "Honda CG",
                LicensePlate = "ABC-1234"
            };

            _motorcycleRepositoryMock
                .Setup(x => x.LicensePlateExistsAsync(command.LicensePlate))
                .ReturnsAsync(false);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(command.Identifier, result.Identifier);
            Assert.Equal(command.Year, result.Year);
            Assert.Equal(command.Model, result.Model);
            Assert.Equal(command.LicensePlate, result.LicensePlate);

            _motorcycleRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Motorcycle>()), Times.Once);
            _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<MotorcycleRegisteredEvent>()), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_Throw_Exception_When_LicensePlate_Already_Exists()
        {
            // Arrange
            var command = new CreateMotorcycleCommand
            {
                Identifier = "MOTO-001",
                Year = 2024,
                Model = "Honda CG",
                LicensePlate = "ABC-1234"
            };

            _motorcycleRepositoryMock
                .Setup(x => x.LicensePlateExistsAsync(command.LicensePlate))
                .ReturnsAsync(true);

            // Act & Assert
            await Assert.ThrowsAsync<DomainException>(() => 
                _handler.Handle(command, CancellationToken.None));

            _motorcycleRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Motorcycle>()), Times.Never);
            _eventPublisherMock.Verify(x => x.PublishAsync(It.IsAny<MotorcycleRegisteredEvent>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_Publish_Event_With_Correct_Data()
        {
            // Arrange
            var command = new CreateMotorcycleCommand
            {
                Identifier = "MOTO-001",
                Year = 2024,
                Model = "Honda CG",
                LicensePlate = "ABC-1234"
            };

            _motorcycleRepositoryMock
                .Setup(x => x.LicensePlateExistsAsync(command.LicensePlate))
                .ReturnsAsync(false);

            MotorcycleRegisteredEvent publishedEvent = null;
            _eventPublisherMock
                .Setup(x => x.PublishAsync(It.IsAny<MotorcycleRegisteredEvent>()))
                .Callback<MotorcycleRegisteredEvent>(evt => publishedEvent = evt);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(publishedEvent);
            Assert.Equal(command.Identifier, publishedEvent.Identifier);
            Assert.Equal(command.Year, publishedEvent.Year);
            Assert.Equal(command.Model, publishedEvent.Model);
            Assert.Equal(command.LicensePlate, publishedEvent.LicensePlate);
        }
    }
}

