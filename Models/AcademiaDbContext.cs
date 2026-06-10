using Microsoft.EntityFrameworkCore;

namespace AcademiaMusicaMVC.Models
{
    public class AcademiaDbContext : DbContext
    {
        public AcademiaDbContext(DbContextOptions<AcademiaDbContext> options) : base(options)
        {
        }

        // Aquí le decimos que cree la tabla llamada "Matriculas" basada en el modelo anterior
        public DbSet<Matricula> Matriculas { get; set; } = null!;
    }
}