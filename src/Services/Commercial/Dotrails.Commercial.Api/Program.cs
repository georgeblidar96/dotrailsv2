using Dotrails.BuildingBlocks.Infrastructure.Persistence;
using Dotrails.BuildingBlocks.Infrastructure.Web;
using Dotrails.Commercial.Application;
using Dotrails.Commercial.Infrastructure;
using Dotrails.Commercial.Infrastructure.Persistence;
using Dotrails.ServiceDefaults;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddCommercialApplication();
builder.Services.AddCommercialInfrastructure(builder.Configuration);
builder.Services.AddEndpoints(typeof(Program).Assembly);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    await app.EnsureDatabaseInitializedAsync<CommercialDbContext>();
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapEndpoints();

app.Run();

public partial class Program;
