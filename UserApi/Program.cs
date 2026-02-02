using Microsoft.EntityFrameworkCore;
using UserApi;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddOpenApi();

builder.Services.AddDbContext<UserDbContext>(cfg =>
{
    string connectionString = builder.Configuration.GetConnectionString("dotnettest")!;
    cfg.UseNpgsql(connectionString);
});

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<UserDbContext>();
    await db.Database.EnsureCreatedAsync();

    if (!await db.Users.AnyAsync())
    {
        db.Users.AddRange(
            new User { Name = "Alice", Email = "alice@example.com" },
            new User { Name = "Bob", Email = "bob@example.com" }
        );
        await db.SaveChangesAsync();
    }
}

app.MapGet("/", async (UserDbContext userDbContext) =>
{
    return await userDbContext.Users.AsNoTracking().ToListAsync();
});

app.Run();