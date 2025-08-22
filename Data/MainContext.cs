using Microsoft.EntityFrameworkCore;

namespace GenericCrud.Data;

public class MainContext(DbContextOptions<MainContext> options) : DbContext(options)
{
    public DbSet<Models.User> Users { get; set; }
}
