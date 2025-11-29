using Microsoft.AspNetCore.Mvc;
using RideX.Application.Services;
using RideX.Domain.ValueObjects;
using System;
using System.Threading.Tasks;

namespace RideX.Api.Controllers
{
    [ApiController]
    [Route("api/ride")]
    public class RideController : ControllerBase
    {
        private readonly RideService _rideService;

        public RideController(RideService rideService)
        {
            _rideService = rideService;
        }

        [HttpPost("request")]
        public async Task<IActionResult> Request([FromBody] RequestDto dto)
        {
            var rideId = await _rideService.RequestRideAsync(dto.UserId, new Location(dto.PickupLat, dto.PickupLng), new Location(dto.DestLat, dto.DestLng));
            return CreatedAtAction(nameof(Get), new { id = rideId }, new { rideId });
        }

        [HttpPost("{id:guid}/accept")]
        public async Task<IActionResult> Accept(Guid id, [FromBody] AcceptDto dto)
        {
            await _rideService.AcceptRideAsync(id, dto.DriverId);
            return NoContent();
        }

        [HttpGet("{id:guid}")]
        public IActionResult Get(Guid id)
        {
            // in this simple sample, reading from in-memory store via DI would be better,
            // but to keep controller minimal we return a simple placeholder.
            return Ok(new { id });
        }
    }

    public record RequestDto(Guid UserId, double PickupLat, double PickupLng, double DestLat, double DestLng);
    public record AcceptDto(Guid DriverId);
}
