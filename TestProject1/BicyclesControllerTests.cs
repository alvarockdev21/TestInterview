using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using WebApplication1.Abstraction;
using WebApplication1.Controllers;
using WebApplication1.Models;
using Xunit;

namespace TestProject1;

public class BicyclesControllerTests
{
    [Fact]
    public async Task GetBycicles_ReturnsOkWithBicycles()
    {
        // Arrange
        var bikes = new List<Bicycle>
        {
            new Bicycle { Id = 1, Name = "Roadster", Brand = "Acme", Price = 100m },
            new Bicycle { Id = 2, Name = "Mountain", Brand = "Contoso", Price = 200m }
        };

        var repoMock = new Mock<IBicycleRepository>();
        repoMock.Setup(r => r.GetBicyclesAsync()).ReturnsAsync(bikes);

        var logger = Mock.Of<ILogger<BicyclesController>>();
        var controller = new BicyclesController(repoMock.Object, logger);

        // Act
        var result = await controller.getBycicles();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsAssignableFrom<IEnumerable<Bicycle>>(ok.Value);
        Assert.Equal(2, System.Linq.Enumerable.Count(returned));
        repoMock.Verify(r => r.GetBicyclesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateBicycle_WhenAddSucceeds_ReturnsOk()
    {
        var bike = new Bicycle { Id = 10, Name = "Test", Brand = "B", Price = 50m };
        var repoMock = new Mock<IBicycleRepository>();
        repoMock.Setup(r => r.AddBicycleAsync(It.IsAny<Bicycle>())).ReturnsAsync(true);
        var controller = new BicyclesController(repoMock.Object, Mock.Of<ILogger<BicyclesController>>());

        var result = await controller.CreateBicycle(bike);

        Assert.IsType<OkResult>(result);
        repoMock.Verify(r => r.AddBicycleAsync(It.Is<Bicycle>(b => b.Id == bike.Id)), Times.Once);
    }

    [Fact]
    public async Task CreateBicycle_WhenAddFails_ReturnsBadRequest()
    {
        var bike = new Bicycle { Id = 11, Name = "Fail", Brand = "B", Price = 60m };
        var repoMock = new Mock<IBicycleRepository>();
        repoMock.Setup(r => r.AddBicycleAsync(It.IsAny<Bicycle>())).ReturnsAsync(false);
        var controller = new BicyclesController(repoMock.Object, Mock.Of<ILogger<BicyclesController>>());

        var result = await controller.CreateBicycle(bike);

        Assert.IsType<BadRequestResult>(result);
        repoMock.Verify(r => r.AddBicycleAsync(It.Is<Bicycle>(b => b.Id == bike.Id)), Times.Once);
    }

    [Fact]
    public async Task UpdateBicycle_WhenUpdateSucceeds_ReturnsOk()
    {
        var bike = new Bicycle { Id = 20, Name = "U", Brand = "B", Price = 70m };
        var repoMock = new Mock<IBicycleRepository>();
        repoMock.Setup(r => r.UpdateBicycleAsync(It.IsAny<Bicycle>())).ReturnsAsync(true);
        var controller = new BicyclesController(repoMock.Object, Mock.Of<ILogger<BicyclesController>>());

        var result = await controller.UpdateBicycle(bike);

        Assert.IsType<OkResult>(result);
        repoMock.Verify(r => r.UpdateBicycleAsync(It.Is<Bicycle>(b => b.Id == bike.Id)), Times.Once);
    }

    [Fact]
    public async Task UpdateBicycle_WhenUpdateFails_ReturnsBadRequest()
    {
        var bike = new Bicycle { Id = 21, Name = "UFail", Brand = "B", Price = 80m };
        var repoMock = new Mock<IBicycleRepository>();
        repoMock.Setup(r => r.UpdateBicycleAsync(It.IsAny<Bicycle>())).ReturnsAsync(false);
        var controller = new BicyclesController(repoMock.Object, Mock.Of<ILogger<BicyclesController>>());

        var result = await controller.UpdateBicycle(bike);

        Assert.IsType<BadRequestResult>(result);
        repoMock.Verify(r => r.UpdateBicycleAsync(It.Is<Bicycle>(b => b.Id == bike.Id)), Times.Once);
    }

    [Fact]
    public async Task DeleteBicycle_WhenDeleteSucceeds_ReturnsOk()
    {
        var repoMock = new Mock<IBicycleRepository>();
        repoMock.Setup(r => r.DeleteBicycleAsync(It.IsAny<int>())).ReturnsAsync(true);
        var controller = new BicyclesController(repoMock.Object, Mock.Of<ILogger<BicyclesController>>());

        var result = await controller.DeleteBicycle(5);

        Assert.IsType<OkResult>(result);
        repoMock.Verify(r => r.DeleteBicycleAsync(5), Times.Once);
    }

    [Fact]
    public async Task DeleteBicycle_WhenDeleteFails_ReturnsBadRequest()
    {
        var repoMock = new Mock<IBicycleRepository>();
        repoMock.Setup(r => r.DeleteBicycleAsync(It.IsAny<int>())).ReturnsAsync(false);
        var controller = new BicyclesController(repoMock.Object, Mock.Of<ILogger<BicyclesController>>());

        var result = await controller.DeleteBicycle(6);

        Assert.IsType<BadRequestResult>(result);
        repoMock.Verify(r => r.DeleteBicycleAsync(6), Times.Once);
    }
}
