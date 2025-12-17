using Domain;
using Microsoft.EntityFrameworkCore;
using Attribute = Domain.Attribute;

namespace DataAccess;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Class>? Classes { get; set; }
    public DbSet<Method>? Methods { get; set; }
    public DbSet<Attribute>? Attributes { get; set; }
    public DbSet<Parameter>? Parameters { get; set; }
    public DbSet<Variable>? Variables { get; set; }
    public DbSet<Interface>? Interfaces { get; set; }
    public DbSet<Namespace>? Namespaces { get; set; }
    public DbSet<ApiKey>? ApiKeys { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(c => c.Id);

            // Una Class tiene una lista de Methods
            entity.HasMany(c => c.Methods)
                .WithOne(m => m.Class)
                .OnDelete(DeleteBehavior.Cascade);

            // Una Class tiene una lista de Attributes
            entity.HasMany(c => c.Attributes)
                .WithOne(a => a.Class)
                .OnDelete(DeleteBehavior.Cascade);

            // Una Class tiene una Class padre (ParentClass)
            entity.HasOne(c => c.ParentClass)
                .WithMany(c => c.ChildClasses)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.ClassNamespace)
                .WithMany(n => n.Classes)
                .HasForeignKey("ClassNamespaceId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Attribute>(entity =>
        {
            entity.HasKey(a => a.Id);

            // Un Attribute tiene un Class Type
            entity.HasOne(a => a.Type)
                .WithMany()
                .HasForeignKey("TypeId")
                .OnDelete(DeleteBehavior.Restrict);

            // Un Attribute pertenece a una Class
            entity.HasOne(a => a.Class)
                .WithMany(c => c.Attributes)
                .HasForeignKey("ClassId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Method>(entity =>
        {
            entity.HasKey(m => m.Id);

            // Un Method tiene una lista de Parameters
            entity.HasMany(m => m.Parameters)
                .WithOne(p => p.Method)
                .OnDelete(DeleteBehavior.Cascade);

            // Un Method tiene una lista de Variables (LocalVariables)
            entity.HasMany(m => m.LocalVariables)
                .WithOne(v => v.Method)
                .OnDelete(DeleteBehavior.Cascade);

            // Un Method tiene una lista de Methods (InvokedMethods)
            entity.HasMany(m => m.InvokedMethods)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "MethodInvocation",
                    j => j.HasOne<Method>().WithMany().HasForeignKey("InvokedMethodId"),
                    j => j.HasOne<Method>().WithMany().HasForeignKey("InvokerMethodId"));

            // Configuración para mapear la lista de strings
            entity.Property(m => m.InvokedMethodsString)
                .HasConversion(
                    v => string.Join(";", v), // Convierte la lista a una cadena delimitada
                    v => v.Split(";", StringSplitOptions.RemoveEmptyEntries).ToList()); // Convierte la cadena a una lista
        });

        modelBuilder.Entity<Parameter>(entity =>
        {
            entity.HasKey(p => p.Id);

            // Un Parameter tiene un Class Type
            entity.HasOne(p => p.Type)
                .WithMany()
                .HasForeignKey("TypeId");
        });

        modelBuilder.Entity<Variable>(entity =>
        {
            entity.HasKey(v => v.Id);

            // Un Variable tiene un Class Type
            entity.HasOne(v => v.Type)
                .WithMany()
                .HasForeignKey("TypeId");
        });

        modelBuilder.Entity<Interface>(entity =>
        {
            entity.HasKey(i => i.Id);

            // Una Interface tiene una lista de Methods
            entity.HasMany(i => i.InterfaceMethods)
                .WithOne(m => m.Interface);

            entity.HasOne(i => i.InterfaceNamespace)
                .WithMany(n => n.Interfaces)
                .HasForeignKey("InterfaceNamespaceId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Namespace>(entity =>
        {
            entity.HasKey(n => n.Id);

            entity.Property(n => n.Name)
                .IsRequired()
                .HasMaxLength(100);

            // Relación padre-hijo (auto-relación) usando shadow property
            entity.HasOne(n => n.Parent)
                .WithMany(n => n.Children)
                .HasForeignKey("ParentId") // Shadow property, no existe en la clase
                .OnDelete(DeleteBehavior.Restrict);

            // Relación con clases
            entity.HasMany(n => n.Classes)
                .WithOne(c => c.ClassNamespace)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación con interfaces
            entity.HasMany(n => n.Interfaces)
                .WithOne(i => i.InterfaceNamespace)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ApiKey>(entity =>
        {
            entity.HasKey(a => a.Id);
        });

        base.OnModelCreating(modelBuilder);
    }
}
