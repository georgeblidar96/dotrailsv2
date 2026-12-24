using Dotrails.BuildingBlocks.Infrastructure.Persistence;
using Dotrails.BuildingBlocks.Infrastructure.Web;
using Dotrails.Identity.Application;
using Dotrails.Identity.Infrastructure;
using Dotrails.Identity.Infrastructure.Persistence;
using Dotrails.ServiceDefaults;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddIdentityApplication();
builder.Services.AddIdentityInfrastructure(builder.Configuration);
builder.Services.AddEndpoints(typeof(Program).Assembly);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    await app.EnsureDatabaseInitializedAsync<IdentityDbContext>();
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapEndpoints();

app.Run();

public partial class Program;
