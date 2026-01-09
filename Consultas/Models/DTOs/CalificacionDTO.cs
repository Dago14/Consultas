using Consultas.Models.Entities;

namespace Consultas.Models.DTOs
{
    public class CalificacionDTO
    {

        public int Id { get; set; }
        public int AlumnoId { get; set; }
        public string Materia { get; set; } = string.Empty;
        public decimal Calificacion { get; set; }
        public string Semestre { get; set; } = string.Empty;
        public AlumnoDTO? Alumno { get; set; }

    }
}
