using Company.Employees.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Company.Employees.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Phone> Phones { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.BirthDate).IsRequired();
            entity.Property(e => e.RoleLevel).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            
            // DocumentNumber como Value Object
            entity.OwnsOne(e => e.DocumentNumber, d =>
            {
                d.Property(dn => dn.Value)
                    .HasColumnName("DocumentNumber")
                    .IsRequired()
                    .HasMaxLength(50);
                // Criar índice único dentro do owned type
                d.HasIndex(dn => dn.Value).IsUnique();
            });

            // Índices únicos
            entity.HasIndex(e => e.Email).IsUnique();

            // Relacionamentos
            entity.HasOne(e => e.Manager)
                .WithMany(e => e.Subordinates)
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Phones)
                .WithOne(p => p.Employee)
                .HasForeignKey(p => p.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Phone>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.EmployeeId).IsRequired();
            
            // PhoneNumber como Value Object
            entity.OwnsOne(p => p.Number, n =>
            {
                n.Property(nn => nn.Value)
                    .HasColumnName("Number")
                    .IsRequired()
                    .HasMaxLength(20);
            });
        });
    }
}

