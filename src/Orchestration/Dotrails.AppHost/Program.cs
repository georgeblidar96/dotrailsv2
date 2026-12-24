var builder = DistributedApplication.CreateBuilder(args);

// === Infrastructure ===
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume("dotrails-postgres-data")
    .WithPgAdmin();

var identityDb = postgres.AddDatabase("dotrails-identity", "dotrails_identity");
var networkOpsDb = postgres.AddDatabase("dotrails-networkops", "dotrails_networkops");
var commercialDb = postgres.AddDatabase("dotrails-commercial", "dotrails_commercial");
var commsDb = postgres.AddDatabase("dotrails-comms", "dotrails_comms");

var redis = builder.AddRedis("redis")
    .WithDataVolume("dotrails-redis-data");

var rabbitMq = builder.AddRabbitMQ("rabbitmq")
    .WithManagementPlugin()
    .WithDataVolume("dotrails-rabbitmq-data");

var mailpit = builder.AddContainer("mailpit", "axllent/mailpit", "latest")
    .WithHttpEndpoint(port: 8025, targetPort: 8025, name: "ui")
    .WithEndpoint(port: 1025, targetPort: 1025, name: "smtp");

// === Microservices ===
var identityApi = builder.AddDotnetProject(
        "identity-api",
        "../../Services/Identity/Dotrails.Identity.Api/Dotrails.Identity.Api.csproj")
    .WithReference(identityDb)
    .WithReference(rabbitMq)
    .WaitFor(identityDb)
    .WaitFor(rabbitMq);

var networkOpsApi = builder.AddDotnetProject(
        "networkops-api",
        "../../Services/NetworkOps/Dotrails.NetworkOps.Api/Dotrails.NetworkOps.Api.csproj")
    .WithReference(networkOpsDb)
    .WithReference(redis)
    .WithReference(rabbitMq)
    .WaitFor(networkOpsDb)
    .WaitFor(redis)
    .WaitFor(rabbitMq);

var commercialApi = builder.AddDotnetProject(
        "commercial-api",
        "../../Services/Commercial/Dotrails.Commercial.Api/Dotrails.Commercial.Api.csproj")
    .WithReference(commercialDb)
    .WithReference(redis)
    .WithReference(rabbitMq)
    .WaitFor(commercialDb)
    .WaitFor(redis)
    .WaitFor(rabbitMq);

var commsApi = builder.AddDotnetProject(
        "comms-api",
        "../../Services/Comms/Dotrails.Comms.Api/Dotrails.Comms.Api.csproj")
    .WithReference(commsDb)
    .WithReference(redis)
    .WithReference(rabbitMq)
    .WithEnvironment("Smtp__Host", "localhost")
    .WithEnvironment("Smtp__Port", "1025")
    .WaitFor(commsDb)
    .WaitFor(redis)
    .WaitFor(rabbitMq)
    .WaitFor(mailpit);

// === YARP API Gateway ===
builder.AddDotnetProject(
        "gateway",
        "../../Gateway/Dotrails.Gateway/Dotrails.Gateway.csproj")
    .WithExternalHttpEndpoints()
    .WithReference(identityApi)
    .WithReference(networkOpsApi)
    .WithReference(commercialApi)
    .WithReference(commsApi)
    .WithReference(redis)
    .WaitFor(identityApi)
    .WaitFor(networkOpsApi)
    .WaitFor(commercialApi)
    .WaitFor(commsApi);

builder.Build().Run();
