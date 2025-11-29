using RideX.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace RideX.Domain.Repositories
{
    public interface IDriverRepository
    {
        Task<Driver> GetAvailableAsyncClosestToAsync(double latitude, double longitude);
        Task UpdateAsync(Driver driver);
    }
}
