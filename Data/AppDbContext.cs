using ComputerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Pc> Pcs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<Manufacturer> Manufacturers { get; set; }
    public DbSet<PcComponent> PcComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Manufacturer
        modelBuilder.Entity<Manufacturer>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.Abbreviation).IsRequired().HasMaxLength(10);
            e.Property(m => m.FullName).IsRequired().HasMaxLength(100);
        });

        // ComponentType
        modelBuilder.Entity<ComponentType>(e =>
        {
            e.HasKey(ct => ct.Id);
            e.Property(ct => ct.Abbreviation).IsRequired().HasMaxLength(10);
            e.Property(ct => ct.Name).IsRequired().HasMaxLength(50);
        });

        // Component
        modelBuilder.Entity<Component>(e =>
        {
            e.HasKey(c => c.Code);
            e.Property(c => c.Code).HasMaxLength(20);
            e.Property(c => c.Name).IsRequired().HasMaxLength(100);
            e.Property(c => c.Description).HasMaxLength(500);

            e.HasOne(c => c.Manufacturer)
                .WithMany(m => m.Components)
                .HasForeignKey(c => c.ManufacturerId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(c => c.ComponentType)
                .WithMany(ct => ct.Components)
                .HasForeignKey(c => c.ComponentTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Pc
        modelBuilder.Entity<Pc>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Name).IsRequired().HasMaxLength(100);
        });

        // PcComponent - klucz złożony
        modelBuilder.Entity<PcComponent>(e =>
        {
            e.HasKey(pc => new { pc.PcId, pc.ComponentCode });

            e.HasOne(pc => pc.Pc)
                .WithMany(p => p.PcComponents)
                .HasForeignKey(pc => pc.PcId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(pc => pc.Component)
                .WithMany(c => c.PcComponents)
                .HasForeignKey(pc => pc.ComponentCode)
                .OnDelete(DeleteBehavior.Restrict);

            e.Property(pc => pc.Amount).IsRequired();
        });
        // Seed data
        modelBuilder.Entity<Manufacturer>().HasData(
            new Manufacturer { Id = 1, Abbreviation = "AMD",  FullName = "Advanced Micro Devices",  FoundationDate = new DateTime(1969, 5, 1) },
            new Manufacturer { Id = 2, Abbreviation = "NV",   FullName = "NVIDIA Corporation",       FoundationDate = new DateTime(1993, 4, 5) },
            new Manufacturer { Id = 3, Abbreviation = "COR",  FullName = "Corsair Gaming Inc.",      FoundationDate = new DateTime(1994, 1, 1) }
        );

        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component { Code = "CPU0000001", Name = "Ryzen 7 7800X3D",           Description = "8-core gaming processor",      ManufacturerId = 1, ComponentTypeId = 1 },
            new Component { Code = "GPU0000001", Name = "RTX 4080 Super",             Description = "High-end gaming graphics card", ManufacturerId = 2, ComponentTypeId = 2 },
            new Component { Code = "RAM0000001", Name = "Corsair Vengeance DDR5 16GB",Description = "DDR5 RAM module 16GB",          ManufacturerId = 3, ComponentTypeId = 3 }
        );

        modelBuilder.Entity<Pc>().HasData(
            new Pc { Id = 1, Name = "Gaming Beast X",    Weight = 12.5, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0),    Stock = 5  },
            new Pc { Id = 2, Name = "Office Mini Pro",   Weight = 4.2,  Warranty = 24, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0),  Stock = 12 },
            new Pc { Id = 3, Name = "Workstation Ultra", Weight = 18.0, Warranty = 48, CreatedAt = new DateTime(2026, 3, 1, 10, 0, 0),    Stock = 3  }
        );

        modelBuilder.Entity<PcComponent>().HasData(
            new PcComponent { PcId = 1, ComponentCode = "CPU0000001", Amount = 1 },
            new PcComponent { PcId = 1, ComponentCode = "GPU0000001", Amount = 1 },
            new PcComponent { PcId = 1, ComponentCode = "RAM0000001", Amount = 2 },
            new PcComponent { PcId = 2, ComponentCode = "CPU0000001", Amount = 1 },
            new PcComponent { PcId = 2, ComponentCode = "RAM0000001", Amount = 1 },
            new PcComponent { PcId = 3, ComponentCode = "GPU0000001", Amount = 2 },
            new PcComponent { PcId = 3, ComponentCode = "RAM0000001", Amount = 4 }
        );
    }
}