using Microsoft.EntityFrameworkCore;
using Viktor.Data.Model;

namespace Viktor.Data;

public class ApplicationDbContext : DbContext
{
    public virtual DbSet<PowerModel> PowerStats { get; set; } = default!;
    public virtual DbSet<TokenModel> Tokens { get; set; } = default!;
    public virtual DbSet<Machine> Machines { get; set; } = default!;

    public ApplicationDbContext(DbContextOptions options) : base(options) {}
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<PowerModel>(b =>
        {
            b.HasKey(r => r.Id);
            b.Property(f => f.Id).ValueGeneratedOnAdd();
            b.ToTable("Power");
        });
    }
}