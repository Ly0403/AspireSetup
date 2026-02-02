using Microsoft.EntityFrameworkCore;

namespace UserApi;

public sealed class UserDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
}
