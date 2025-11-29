# RideX - DDD Sample (.NET)

This is a minimal Domain-Driven Design (DDD) example for a ride-hailing application called **RideX**.
It demonstrates domain, application, infrastructure, and API layers with aggregates, entities, value objects,
repositories, domain events and simple services.

Language: C# (.NET) — code targets .NET 7 (but code is simple and should work on .NET 6+).

## Project layout
- src/RideX.Domain: Domain layer (entities, value objects, aggregates, events, repository interfaces)
- src/RideX.Application: Application layer (use-cases / services implementing domain logic)
- src/RideX.Infrastructure: Infrastructure (in-memory repository implementations)
- src/RideX.Api: Minimal ASP.NET Core Web API exposing endpoints for creating ride requests and accepting rides

This sample is intentionally small and focused on patterns and structure rather than production-ready features.

## How to open
- Open solution in VS Code or Visual Studio (no .sln included; create one if needed).
- Build each project with `dotnet build`.
- Run API: `cd src/RideX.Api` then `dotnet run`.

## Included
- Domain entities (User, Driver, RideRequest, Ride)
- Location value object
- RideAggregate root
- IRepository interfaces and in-memory implementations
- Simple event publishing via IDomainEventDispatcher
- Application services: RideService to request and accept rides
- API controllers: /ride/request and /ride/{id}/accept

