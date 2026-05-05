using Intermediate.API.DTOs;
using Intermediate.API.Models.Entities;
using Intermediate.API.Models.Enums;
using Intermediate.API.Repositories.Interfaces;
using Intermediate.API.Services;
using Moq;
using Xunit;

namespace Intermediate.Tests;

public class ListingServiceTests
{
    private readonly Mock<IListingRepository> _mockRepo;
    private readonly ListingService _service;

    public ListingServiceTests()
    {
        _mockRepo = new Mock<IListingRepository>();
        _service = new ListingService(_mockRepo.Object);
    }

    [Fact]
    public async Task CreateListingAsync_ShouldReturnReadDto_WhenSuccessful()
    {
        // Arrange
        var createDto = new ListingCreateDto
        {
            Title = "Test Home",
            Price = 1000,
            Type = ListingType.House,
            Address = "Test Address"
        };
        var userId = 1;

        _mockRepo.Setup(r => r.AddAsync(It.IsAny<Listing>())).Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.SaveChangesAsync()).ReturnsAsync(true);

        // Act
        var result = await _service.CreateListingAsync(createDto, userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createDto.Title, result.Title);
        Assert.Equal(userId, result.UserId);
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Listing>()), Times.Once);
    }

    [Fact]
    public async Task GetAllListingsAsync_ShouldFilterByPrice()
    {
        // Arrange
        var listings = new List<Listing>
        {
            new Listing { Id = 1, Title = "Cheap", Price = 500, Type = ListingType.House },
            new Listing { Id = 2, Title = "Expensive", Price = 2000, Type = ListingType.House }
        };
        _mockRepo.Setup(r => r.GetWithImagesAsync()).ReturnsAsync(listings);

        // Act
        var result = await _service.GetAllListingsAsync(null, 0, 1000, null);

        // Assert
        Assert.Single(result);
        Assert.Equal("Cheap", result.First().Title);
    }

    [Fact]
    public async Task UpdateListingAsync_ShouldReturnFalse_WhenUserNotOwner()
    {
        // Arrange
        var listingId = 1;
        var userId = 1;
        var existingListing = new Listing { Id = listingId, UserId = 2 };
        _mockRepo.Setup(r => r.GetByIdAsync(listingId)).ReturnsAsync(existingListing);

        // Act
        var result = await _service.UpdateListingAsync(listingId, new ListingUpdateDto(), userId);

        // Assert
        Assert.False(result);
    }
}
