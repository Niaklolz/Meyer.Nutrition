var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("meyer-nutrition-db");

var mongo = builder.AddMongoDB("mongodb")
    .WithDataVolume()
    .AddDatabase("meyer-nutrition-logs");

builder.AddProject<Projects.Meyer_Nutrition_Web>("web")
    .WithReference(postgres)
    .WithReference(mongo)
    .WaitFor(postgres)
    .WaitFor(mongo);

builder.Build().Run();
