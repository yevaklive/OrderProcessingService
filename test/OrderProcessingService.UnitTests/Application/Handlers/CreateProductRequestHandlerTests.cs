using System;
using Moq;
using OrderProcessingService.Application.Handlers;
using OrderProcessingService.Application.Interfaces;
using OrderProcessingService.Application.Requests;
using OrderProcessingService.Core.Enums;
using OrderProcessingService.Core.Models;
using Serilog;

namespace OrderProcessingService.UnitTests.Application.Handlers;


public class CreateProductRequestHandlerTests
{
    [Fact]
    public async Task HandleAsync_ShouldAddAndUpdateOrder()
    {
        // Arrange
        var mockRepo = new Mock<IOrderRepository>();
        var mockLogger = new Mock<ILogger>();

        var handler = new CreateProductRequestHandler(mockRepo.Object, mockLogger.Object);

        var request = new CreateProductRequest
        {
            CustomerId = 1,
            ItemIds = [1, 2]
        };

        // Act
        await handler.HandleAsync(request, CancellationToken.None);

        // Assert
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);

        mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);

        mockLogger.Verify(l => l.Information(It.IsAny<string>()), Times.AtLeast(4));
    }
}
