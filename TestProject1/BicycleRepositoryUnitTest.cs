using Bogus;
using Moq;
using WebApplication1.Abstraction;
using WebApplication1.Models;

namespace TestProject1;

public class BicycleRepositoryUnitTest
{
    [Fact]
    public async Task GetBicycles_ShouldReturnList()
    {
        // Arrange
        var mockService = new Mock<IBicycleRepository>();

        var faker = new Faker<Bicycle>()
            .RuleFor(b => b.Price, f => f.Random.Int(10000, 20000))
            .RuleFor(b => b.Id, f => f.Random.Int(1, 100))
            .RuleFor(b => b.Name, f => f.Commerce.ProductName())
            .RuleFor(b => b.Brand, f => f.Company.CompanyName())
            .Generate(10);

        mockService.Setup(s => s.GetBicyclesAsync()).ReturnsAsync(faker);

        // Act
        var result = await mockService.Object.GetBicyclesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(10, result.Count());
        mockService.Verify(s => s.GetBicyclesAsync(), Times.Once);
    }

    

    [Fact]
    public async Task AddBicycle_ShouldInvokeAdd()
    {
        // Arrange
        var mockService = new Mock<IBicycleRepository>();

        var bike = new Faker<Bicycle>()
            .RuleFor(b => b.Price, f => f.Random.Int(10000, 20000))
            .RuleFor(b => b.Id, f => f.Random.Int(101, 200))
            .RuleFor(b => b.Name, f => f.Commerce.ProductName())
            .RuleFor(b => b.Brand, f => f.Company.CompanyName())
            .Generate();

        mockService.Setup(s => s.AddBicycleAsync(It.IsAny<Bicycle>())).ReturnsAsync(true);

        // Act
        await mockService.Object.AddBicycleAsync(bike);

        // Assert
        mockService.Verify(s => s.AddBicycleAsync(It.Is<Bicycle>(b => b.Id == bike.Id)), Times.Once);
    }

    [Fact]
    public async Task UpdateBicycle_ShouldInvokeUpdate()
    {
        // Arrange
        var mockService = new Mock<IBicycleRepository>();

        var bike = new Faker<Bicycle>()
            .RuleFor(b => b.Price, f => f.Random.Int(10000, 20000))
            .RuleFor(b => b.Id, f => f.Random.Int(201, 300))
            .RuleFor(b => b.Name, f => f.Commerce.ProductName())
            .RuleFor(b => b.Brand, f => f.Company.CompanyName())
            .Generate();

        mockService.Setup(s => s.UpdateBicycleAsync(It.IsAny<Bicycle>())).ReturnsAsync(true);

        // Act
        await mockService.Object.UpdateBicycleAsync(bike);

        // Assert
        mockService.Verify(s => s.UpdateBicycleAsync(It.Is<Bicycle>(b => b.Id == bike.Id)), Times.Once);
    }

    [Fact]
    public async Task DeleteBicycle_ShouldInvokeDelete()
    {
        // Arrange
        var mockService = new Mock<IBicycleRepository>();

        mockService.Setup(s => s.DeleteBicycleAsync(It.IsAny<int>())).ReturnsAsync(true);

        // Act
        await mockService.Object.DeleteBicycleAsync(5);

        // Assert
        mockService.Verify(s => s.DeleteBicycleAsync(5), Times.Once);
    }
}
