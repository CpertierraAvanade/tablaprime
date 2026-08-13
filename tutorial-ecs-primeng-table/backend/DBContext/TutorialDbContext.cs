using Microsoft.EntityFrameworkCore;
using TutorialExample.Models;

namespace TutorialExample.Models {
    /// <summary>
    /// DbContext de ejemplo. En un proyecto real se genera con scaffolding
    /// (dotnet ef dbcontext scaffold) o se define manualmente.
    /// </summary>
    public class TutorialDbContext : DbContext {
        public TutorialDbContext(DbContextOptions<TutorialDbContext> options) : base(options) { }

        public DbSet<UserTable> Users => Set<UserTable>();

        /// <summary>Tabla que almacena las vistas guardadas por usuario.</summary>
        public DbSet<TableView> TableViews => Set<TableView>();

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<UserTable>(entity => {
                entity.ToTable("Users");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(50);
            });
            modelBuilder.Entity<TableView>(entity => {
                entity.ToTable("TableViews");
                entity.HasKey(e => e.Id);
            });

            // Registra la función SQL que permite la búsqueda global en fechas.
            // Requiere ejecutar el script "04 FormatDateWithCulture.sql".
            modelBuilder.HasDbFunction(() => TutorialDbFunctions.FormatDateWithCulture(default, default!, default!, default!))
                        .HasName("FormatDateWithCulture")
                        .HasSchema("dbo");
        }
    }

    /// <summary>
    /// Placeholder que mapea la función SQL FormatDateWithCulture a C#.
    /// No se ejecuta en .NET: EF Core lo traduce a SQL.
    /// </summary>
    public static class TutorialDbFunctions {
        [DbFunction("FormatDateWithCulture", "dbo")]
        public static string FormatDateWithCulture(DateTime inputDate, string format, string timezone, string culture) {
            throw new NotImplementedException("This method is a placeholder for calling a database function.");
        }
    }
}
