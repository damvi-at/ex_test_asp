using Microsoft.EntityFrameworkCore;
using Videojocs.Models;

namespace TestAsp.Data;

public class VideojocsContext : DbContext {
    public VideojocsContext(DbContextOptions<VideojocsContext> options) : base(options) { }

    public DbSet<Estudi> Estudis { get; set; }
    public DbSet<Videojoc> Videojocs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.Entity<Videojoc>()
            .HasOne(v => v.Estudi)
            .WithMany(e => e.Videojocs)
            .HasForeignKey("EstudiID")
            .IsRequired();

        // SQLite no sap comparar ni ordenar decimals: el desem com a REAL
        modelBuilder.Entity<Videojoc>()
            .Property(v => v.Preu)
            .HasConversion<double>();
    }
}
