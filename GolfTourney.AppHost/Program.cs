var builder = DistributedApplication.CreateBuilder(args);

var silo = builder.AddProject<Projects.GolfTourney_Silo>("silo");

var api = builder.AddProject<Projects.GolfTourney_Api>("api")
    .WithReference(silo)
    .WithExternalHttpEndpoints();

builder.AddProject<Projects.GolfTourney_Dashboard>("dashboard")
    .WithReference(api)
    .WithExternalHttpEndpoints();

builder.Build().Run();
