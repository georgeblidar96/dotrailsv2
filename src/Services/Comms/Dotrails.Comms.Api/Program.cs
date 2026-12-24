using Dotrails.BuildingBlocks.Infrastructure.Persistence;
using Dotrails.BuildingBlocks.Infrastructure.Web;
using Dotrails.Comms.Api.Hubs;
using Dotrails.Comms.Application;
using Dotrails.Comms.Infrastructure;
using Dotrails.Comms.Infrastructure.Persistence;
using Dotrails.ServiceDefaults;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddCommsApplication();
builder.Services.AddCommsInfrastructure(builder.Configuration);
builder.Services.AddEndpoints(typeof(Program).Assembly);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    await app.EnsureDatabaseInitializedAsync<CommsDbContext>();
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapEndpoints();
app.MapHub<LiveRailHub>("/hubs/live");

app.Run();

public partial class Program;
