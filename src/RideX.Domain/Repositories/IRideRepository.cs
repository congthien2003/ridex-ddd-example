using RideX.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace RideX.Domain.Repositories
{
    public interface IRideRepository
    {
        Task<Ride> GetAsync(Guid id);
        Task SaveAsync(Ride ride);
    }
}
