using RideX.Domain.ValueObjects;
using System;

namespace RideX.Domain.Entities
{
    public class RideRequest
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public Location Pickup { get; private set; }
        public Location Destination { get; private set; }
        public DateTime RequestedAt { get; private set; }

        public RideRequest(Guid id, Guid userId, Location pickup, Location destination)
        {
            Id = id;
            UserId = userId;
            Pickup = pickup;
            Destination = destination;
            RequestedAt = DateTime.UtcNow;
        }
    }
}
