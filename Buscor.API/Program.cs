using Buscor.Application.Abstractions;
using Buscor.Application.Features.Trips.Commands;
using Buscor.Application.Features.Trips.Queries;
using Buscor.Infrastructure.DependencyInjection;
using Buscor.Application.Features.Drivers.Queries;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Buscor.Application.Features.DriverAssignments.Commands;
using Microsoft.Identity.Web;
using Buscor.Application.Features.DriverAssignments.Queries;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<StartTripService>();
builder.Services.AddScoped<GetTripService>();
builder.Services.AddScoped<GetAuthenticatedDriverService>();
builder.Services.AddScoped<AssignDriverService>();
builder.Services.AddScoped<GetDriverSchedulesService>();
builder.Services.AddScoped<CreateTripService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(
        builder.Configuration.GetSection("AzureAd"));

builder.Services.AddAuthorization();

var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
