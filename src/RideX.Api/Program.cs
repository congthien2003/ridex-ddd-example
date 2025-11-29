using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RideX.Application.Services;
using RideX.Domain.Events;
using RideX.Domain.Repositories;
using RideX.Infrastructure.Events;
using RideX.Infrastructure.InMemory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI - wire interfaces to in-memory implementations
builder.Services.AddSingleton<IRideRepository, InMemoryRideRepository>();
builder.Services.AddSingleton<IDriverRepository, InMemoryDriverRepository>();
builder.Services.AddSingleton<IDomainEventDispatcher, SimpleDispatcher>();

builder.Services.AddScoped<RideService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
