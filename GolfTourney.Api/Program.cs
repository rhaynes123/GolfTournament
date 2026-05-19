using GolfTourney.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.UseOrleansClient(client => client.UseLocalhostClustering());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapDefaultEndpoints();
app.MapScoreEndpoints();
app.MapStatsEndpoints();
app.Run();
