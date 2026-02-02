var builder = DistributedApplication.CreateBuilder(args);


var username = builder.AddParameter("username", "test");
var password = builder.AddParameter("password", "test");

var postgres = builder
    .AddPostgres("dotnettest")
    .WithUserName(username)
    .WithPassword(password)
    .WithDataVolume();

builder
    .AddProject<Projects.UserApi>("userapi")
    .WithReference(postgres);

builder.Build().Run();
