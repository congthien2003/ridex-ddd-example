using RideX.Domain.Entities;
using RideX.Domain.Repositories;
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace RideX.Infrastructure.InMemory
{
    public class InMemoryRideRepository : IRideRepository
    {
        private readonly ConcurrentDictionary<Guid, Ride> _store = new();

        public Task<Ride> GetAsync(Guid id)
        {
            _store.TryGetValue(id, out var ride);
            return Task.FromResult(ride);
        }

        public Task SaveAsync(Ride ride)
        {
            _store[ride.Id] = ride;
            return Task.CompletedTask;
        }
    }
}
