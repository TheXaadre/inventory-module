using InventoryModule.interfaces;
using InventoryModule.Models;
using InventoryModule.ViewModels;
using Moq;
using Xunit;

namespace InventoryModule.Tests
{
    // Requires: dotnet add package xunit / Moq / xunit.runner.visualstudio
    public class InventoryListViewModelTests
    {
        [Fact]
        public async Task LoadItemsAsync_OnSuccess_PopulatesItems()
        {
            // Arrange
            var mockApi = new Mock<IInventoryApiService>();
            var fakeItems = new List<InventoryItem>
            {
                new() { ItemId = 1, ItemName = "Test Item", CurrentQuantity = 10, LastUpdated = DateTime.Now }
            };
            mockApi.Setup(x => x.GetInventoryItemsAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(Result<List<InventoryItem>>.Success(fakeItems));

            var viewModel = new InventoryListViewModel(mockApi.Object);

            // Act
            await viewModel.LoadItemsCommand.ExecuteAsync(null);

            // Assert
            Assert.Single(viewModel.Items);
            Assert.Equal("Test Item", viewModel.Items[0].ItemName);
            Assert.Null(viewModel.ErrorMessage);
            Assert.False(viewModel.IsBusy);
        }

        [Fact]
        public async Task LoadItemsAsync_OnFailure_SetsErrorMessage()
        {
            // Arrange
            var mockApi = new Mock<IInventoryApiService>();
            mockApi.Setup(x => x.GetInventoryItemsAsync(It.IsAny<CancellationToken>()))
                   .ReturnsAsync(Result<List<InventoryItem>>.Failure("Network unreachable"));

            var viewModel = new InventoryListViewModel(mockApi.Object);

            // Act
            await viewModel.LoadItemsCommand.ExecuteAsync(null);

            // Assert
            Assert.Empty(viewModel.Items);
            Assert.Equal("Network unreachable", viewModel.ErrorMessage);
        }
    }

    public class InventoryDetailViewModelTests
    {
        [Fact]
        public async Task SaveAsync_WithNegativeQuantity_DoesNotCallApi()
        {
            // Arrange
            var mockApi = new Mock<IInventoryApiService>();
            var viewModel = new InventoryDetailViewModel(mockApi.Object)
            {
                Item = new InventoryItem { ItemId = 1, ItemName = "Test", CurrentQuantity = 5 },
                EditedQuantity = -3
            };

            // Act
            await viewModel.SaveCommand.ExecuteAsync(null);

            // Assert
            mockApi.Verify(x => x.UpdateQuantityAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
            Assert.Equal("Quantity cannot be negative.", viewModel.ErrorMessage);
        }
    }
}
