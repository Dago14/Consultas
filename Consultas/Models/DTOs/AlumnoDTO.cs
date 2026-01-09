using Consultas.Models.Entities;

namespace Consultas.Models.DTOs
{
    public class AlumnoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Edad { get; set; }
        public string Carrera { get; set; } = string.Empty;
        public List<CalificacionDTO>? Calificaciones { get; set; }
    }
}
