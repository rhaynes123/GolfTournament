var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();

builder.UseOrleans(silo =>
{
    silo.UseLocalhostClustering();
    silo.AddMemoryGrainStorage("Default");
});

builder.Build().Run();
