using RideX.Domain.Entities;
using RideX.Domain.Repositories;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;

namespace RideX.Infrastructure.InMemory
{
    public class InMemoryDriverRepository : IDriverRepository
    {
        private readonly ConcurrentDictionary<Guid, Driver> _drivers = new();

        public InMemoryDriverRepository()
        {
            // seed some drivers
            var d1 = new Driver(Guid.NewGuid(), "Alice", "Toyota Prius", true);
            var d2 = new Driver(Guid.NewGuid(), "Bob", "Honda Civic", true);
            _drivers[d1.Id] = d1;
            _drivers[d2.Id] = d2;
        }

        public Task<Driver> GetAvailableAsyncClosestToAsync(double latitude, double longitude)
        {
            // naive: return first available
            var driver = _drivers.Values.FirstOrDefault(d => d.IsAvailable);
            return Task.FromResult(driver);
        }

        public Task UpdateAsync(Driver driver)
        {
            _drivers[driver.Id] = driver;
            return Task.CompletedTask;
        }
    }
}
