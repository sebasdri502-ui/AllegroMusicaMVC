using System;

namespace AcademiaMusicaMVC.Models
{
    public class Matricula
    {
        // Entity Framework entiende automáticamente que este campo será la Llave Primaria e Identity
        public int Id { get; set; }

        public string Estudiante { get; set; } = null!;

        public string Instrumento { get; set; } = null!;

        public DateTime FechaMatricula { get; set; }

        public bool Activo { get; set; }
    }
}