using RideX.Domain.Entities;
using RideX.Domain.Events;
using RideX.Domain.Repositories;
using RideX.Domain.ValueObjects;
using System;
using System.Threading.Tasks;

namespace RideX.Application.Services
{
    public class RideService
    {
        private readonly IRideRepository _rideRepository;
        private readonly IDriverRepository _driverRepository;
        private readonly IDomainEventDispatcher _eventDispatcher;

        public RideService(IRideRepository rideRepository, IDriverRepository driverRepository, IDomainEventDispatcher eventDispatcher)
        {
            _rideRepository = rideRepository;
            _driverRepository = driverRepository;
            _eventDispatcher = eventDispatcher;
        }

        public async Task<Guid> RequestRideAsync(Guid userId, Location pickup, Location destination)
        {
            var ride = new Ride(Guid.NewGuid(), userId, pickup, destination);
            await _rideRepository.SaveAsync(ride);

            await _eventDispatcher.PublishAsync(new RideRequestedEvent(ride.Id, userId));
            return ride.Id;
        }

        public async Task AcceptRideAsync(Guid rideId, Guid driverId)
        {
            var ride = await _rideRepository.GetAsync(rideId);
            if (ride == null) throw new InvalidOperationException("Ride not found");

            ride.AssignDriver(driverId);
            await _rideRepository.SaveAsync(ride);

            await _eventDispatcher.PublishAsync(new RideAcceptedEvent(ride.Id, driverId));
        }
    }
}
