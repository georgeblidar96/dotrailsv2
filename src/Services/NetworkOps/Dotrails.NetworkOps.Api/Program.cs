using Dotrails.BuildingBlocks.Infrastructure.Persistence;
using Dotrails.BuildingBlocks.Infrastructure.Web;
using Dotrails.NetworkOps.Application;
using Dotrails.NetworkOps.Infrastructure;
using Dotrails.NetworkOps.Infrastructure.Persistence;
using Dotrails.ServiceDefaults;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddNetworkOpsApplication();
builder.Services.AddNetworkOpsInfrastructure(builder.Configuration);
builder.Services.AddEndpoints(typeof(Program).Assembly);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    await app.EnsureDatabaseInitializedAsync<NetworkOpsDbContext>();
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapEndpoints();

app.Run();

public partial class Program;
