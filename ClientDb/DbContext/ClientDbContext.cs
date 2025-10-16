namespace ClientDb.DbContext;

using ClientDb.Entity;
using Microsoft.EntityFrameworkCore;

public class ClientDbContext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ServerDb;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False");
    }
    public DbSet<User>? Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
    }

}
