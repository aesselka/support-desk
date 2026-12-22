using Microsoft.EntityFrameworkCore;
using SupportDesk.Models;

namespace SupportDesk.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Comment> Comments => Set<Comment>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>().Property(t => t.Status).HasConversion<string>();
        modelBuilder.Entity<Ticket>().HasOne(t => t.Client).WithMany( c => c.Tickets).OnDelete(DeleteBehavior.Restrict);
    }

}