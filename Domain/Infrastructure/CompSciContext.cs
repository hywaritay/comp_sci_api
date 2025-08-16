using CompSci.Domain.Infrastructure.Entity;
using Microsoft.EntityFrameworkCore;

namespace CompSci.Domain.Infrastructure;

public class CompSciContext(DbContextOptions<CompSciContext> options) : DbContext(options)
{
    public DbSet<AppConfig>? AppConfig { get; set; }
    public DbSet<AuditLog>? AuditLog { get; set; }
    public DbSet<AlertNotif>? AlertNotif { get; set; }
    public DbSet<ApiUser>? ApiUser { get; set; }
    public DbSet<ApiPermission>? ApiPermission { get; set; }
    public DbSet<ApiUserPermission>? ApiUserPermission { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ApiUserPermission>().Navigation(e => e.FkPermission).AutoInclude();
        modelBuilder.Entity<ApiUserPermission>().Navigation(e => e.FkUser).AutoInclude();
    }
}