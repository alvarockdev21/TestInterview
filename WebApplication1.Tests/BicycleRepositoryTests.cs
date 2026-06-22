using System;
using System.Threading.Tasks;
using Xunit;
using Microsoft.Extensions.Logging.Abstractions;
using WebApplication1.Repository;
using WebApplication1.Models;
using System.Collections.Generic;

namespace WebApplication1.Tests
{
    public class BicycleRepositoryTests
    {
        [Fact]
        public async Task GetBicyclesAsync_ReturnsEmpty_WhenConnectionFactoryThrows()
        {
            var logger = new NullLogger<BicycleRepository>();
            Func<System.Data.IDbConnection> factory = () => throw new InvalidOperationException("fail");
            var repo = new BicycleRepository(logger, factory);

            var result = await repo.GetBicyclesAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task CreateBycicle_ReturnsFalse_WhenConnectionFactoryThrows()
        {
            var logger = new NullLogger<BicycleRepository>();
            Func<System.Data.IDbConnection> factory = () => throw new InvalidOperationException("fail");
            var repo = new BicycleRepository(logger, factory);

            var bike = new Bicycle { Id = 0, Name = "Test", Price = 10m, Brand = "X" };
            var result = await repo.CreateBycicle(bike);

            Assert.False(result);
        }

        [Fact]
        public async Task UpdateBycicle_ReturnsFalse_WhenConnectionFactoryThrows()
        {
            var logger = new NullLogger<BicycleRepository>();
            Func<System.Data.IDbConnection> factory = () => throw new InvalidOperationException("fail");
            var repo = new BicycleRepository(logger, factory);

            var bike = new Bicycle { Id = 1, Name = "Test", Price = 10m, Brand = "X" };
            var result = await repo.UpdateBycicle(bike);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteBycicle_ReturnsFalse_WhenConnectionFactoryThrows()
        {
            var logger = new NullLogger<BicycleRepository>();
            Func<System.Data.IDbConnection> factory = () => throw new InvalidOperationException("fail");
            var repo = new BicycleRepository(logger, factory);

            var result = await repo.DeleteBycicle(123);

            Assert.False(result);
        }
    }
}
