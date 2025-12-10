using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AlienZooManager.Models;

public partial class AlienZooDbContext : DbContext
{
    public AlienZooDbContext()
    {
    }

    public AlienZooDbContext(DbContextOptions<AlienZooDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Animal> Animals { get; set; }

    public virtual DbSet<FoodStock> FoodStocks { get; set; }

    public virtual DbSet<Habitat> Habitats { get; set; }

    public virtual DbSet<Keeper> Keepers { get; set; }

    public virtual DbSet<Species> Species { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=tcp:alienzooserver.database.windows.net,1433;Initial Catalog=AlienZooDB;Persist Security Info=False;User ID=adminuser;Password=Gigafasz14;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>(entity =>
        {
            entity.HasKey(e => e.AnimalId).HasName("PK__Animals__A21A7327BBE463BF");

            entity.Property(e => e.AnimalId).HasColumnName("AnimalID");
            entity.Property(e => e.ArrivalDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.HabitatId).HasColumnName("HabitatID");
            entity.Property(e => e.KeeperId).HasColumnName("KeeperID");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.SpeciesId).HasColumnName("SpeciesID");

            entity.HasOne(d => d.Habitat).WithMany(p => p.Animals)
                .HasForeignKey(d => d.HabitatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Animals_Habitats");

            entity.HasOne(d => d.Keeper).WithMany(p => p.Animals)
                .HasForeignKey(d => d.KeeperId)
                .HasConstraintName("FK_Animals_Keepers");

            entity.HasOne(d => d.Species).WithMany(p => p.Animals)
                .HasForeignKey(d => d.SpeciesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Animals_Species");
        });

        modelBuilder.Entity<FoodStock>(entity =>
        {
            entity.HasKey(e => e.StockId).HasName("PK__FoodStoc__2C83A9E22DB428D2");

            entity.ToTable("FoodStock");

            entity.Property(e => e.StockId).HasColumnName("StockID");
            entity.Property(e => e.FoodName).HasMaxLength(50);
            entity.Property(e => e.HabitatId).HasColumnName("HabitatID");
            entity.Property(e => e.LastRestocked).HasColumnType("datetime");

            entity.HasOne(d => d.Habitat).WithMany(p => p.FoodStocks)
                .HasForeignKey(d => d.HabitatId)
                .HasConstraintName("FK_FoodStock_Habitats");
        });

        modelBuilder.Entity<Habitat>(entity =>
        {
            entity.HasKey(e => e.HabitatId).HasName("PK__Habitats__8392B79BE0711289");

            entity.Property(e => e.HabitatId).HasColumnName("HabitatID");
            entity.Property(e => e.ClimateType).HasMaxLength(50);
            entity.Property(e => e.IsDangerous).HasDefaultValue(false);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Keeper>(entity =>
        {
            entity.HasKey(e => e.KeeperId).HasName("PK__Keepers__7697CABBBA15E1B3");

            entity.Property(e => e.KeeperId).HasColumnName("KeeperID");
            entity.Property(e => e.ExpertiseLevel).HasMaxLength(20);
            entity.Property(e => e.HireDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Species>(entity =>
        {
            entity.HasKey(e => e.SpeciesId).HasName("PK__Species__A938047FF7B34681");

            entity.HasIndex(e => e.Name, "UQ__Species__737584F6B801008F").IsUnique();

            entity.Property(e => e.SpeciesId).HasColumnName("SpeciesID");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.OriginPlanet).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
