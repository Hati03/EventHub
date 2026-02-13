using Moq;
using EventHub.Application.Interfaces;
using EventHub.Application.Services;
using EventHub.Domain;
using Xunit;

namespace EventHub.Tests
{
    public class TicketServiceTests
    {
        private readonly Mock<IEventRepository> _eventRepoMock;
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly TicketService _service;

        public TicketServiceTests()
        {
            _eventRepoMock = new Mock<IEventRepository>();
            _userRepoMock = new Mock<IUserRepository>();
            _service = new TicketService(_eventRepoMock.Object, _userRepoMock.Object);
        }

        [Fact]
        public async Task BuyTicket_ShouldDecreaseSeats_WhenAvailable()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            _userRepoMock.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync(new User());

            // Връщаме събитие с 10 места
            _eventRepoMock.Setup(x => x.GetByIdAsync(eventId))
                .ReturnsAsync(new Event { Id = eventId, AvailableSeats = 10 });

            // Act
            var result = await _service.BuyTicketAsync(userId, eventId);

            // Assert
            Assert.True(result);
            // Проверяваме дали е извикан Update със събитие, което вече има 9 места (или по-малко от 10)
            _eventRepoMock.Verify(x => x.UpdateAsync(It.Is<Event>(e => e.AvailableSeats == 9)), Times.Once);
        }

        [Fact]
        public async Task BuyTicket_ShouldReturnFalse_WhenNoSeats()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var eventId = Guid.NewGuid();

            _userRepoMock.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync(new User());
            _eventRepoMock.Setup(x => x.GetByIdAsync(eventId))
                .ReturnsAsync(new Event { Id = eventId, AvailableSeats = 0 }); // Няма места

            // Act
            var result = await _service.BuyTicketAsync(userId, eventId);

            // Assert
            Assert.False(result);
            _eventRepoMock.Verify(x => x.UpdateAsync(It.IsAny<Event>()), Times.Never);
        }
    }
}
