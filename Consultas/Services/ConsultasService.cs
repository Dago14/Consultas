using Consultas.Models.Entities;
using Consultas.Repository;

namespace Consultas.Services
{
    public class ConsultasService
    {
        private readonly Repository<Alumnos> _alumnosRepository;
        private readonly Alumnos2Context _context;

        public ConsultasService(
            Repository<Alumnos> alumnosRepository,
            Alumnos2Context context)
        {
            _alumnosRepository = alumnosRepository;
            _context = context;
        }

       
        public object GetAllAlumnos()
        {
            var alumnos = _alumnosRepository.GetAll().ToList();
            return new
            {
                ConsultaSql = "SELECT * FROM Alumnos",
                Resultados = alumnos
            };
        }

        
        public object GetAlumnosAprobados()
        {
            var aprobados = _context.Alumnos
                .Where(a => a.Calificacion >= 6)
                .Select(a => new
                {
                    a.Id,
                    a.Nombre,
                    a.Calificacion,
                    Estatus = "Aprobado"
                })
                .ToList();

            return new
            {
                ConsultaSql = "SELECT * FROM Alumnos WHERE Calificacion >= 6",
                Resultados = aprobados
            };
        }

        public object GetAlumnosReprobados()
        {
            var reprobados = _context.Alumnos
                .Where(a => a.Calificacion < 6)
                .Select(a => new
                {
                    a.Id,
                    a.Nombre,
                    a.Calificacion,
                    Estatus = "Reprobado"
                })
                .ToList();

            return new
            {
                ConsultaSql = "SELECT * FROM Alumnos WHERE Calificacion < 6",
                Resultados = reprobados
            };
        }

        public object GetCountAlumnos()
        {
            var total = _context.Alumnos.Count();
            return new
            {
                ConsultaSql = "SELECT COUNT(*) FROM Alumnos",
                Resultados = new { TotalAlumnos = total }
            };
        }

        
        public object GetAlumnosOrderBy()
        {
            var ordenados = _context.Alumnos
                .OrderByDescending(a => a.Calificacion)
                .Select(a => new
                {
                    a.Id,
                    a.Nombre,
                    a.Calificacion,
                    Posicion = _context.Alumnos
                        .OrderByDescending(a2 => a2.Calificacion)
                        .ToList()
                        .IndexOf(a) + 1
                })
                .ToList();

            return new
            {
                ConsultaSql = "SELECT * FROM Alumnos ORDER BY Calificacion DESC",
                Resultados = ordenados
            };
        }

       
        public object GetAlumnoById(int id)
        {
            var alumno = _alumnosRepository.Get(id);

            if (alumno == null)
            {
                return new
                {
                    ConsultaSql = $"SELECT * FROM Alumnos WHERE Id = {id}",
                    Resultados = new { Mensaje = $"No se encontró alumno con ID {id}" }
                };
            }

            return new
            {
                ConsultaSql = $"SELECT * FROM Alumnos WHERE Id = {id}",
                Resultados = new
                {
                    alumno.Id,
                    alumno.Nombre,
                    alumno.Calificacion,
                    Estatus = alumno.Calificacion >= 6 ? "Aprobado" : "Reprobado"
                }
            };
        }

       
        public object GetEstadisticas()
        {
            var totalAlumnos = _context.Alumnos.Count();
            var aprobados = _context.Alumnos.Count(a => a.Calificacion >= 6);
            var reprobados = _context.Alumnos.Count(a => a.Calificacion < 6);
            var promedio = _context.Alumnos.Average(a => a.Calificacion);
            var maxCalificacion = _context.Alumnos.Max(a => a.Calificacion);
            var minCalificacion = _context.Alumnos.Min(a => a.Calificacion);

            return new
            {
                ConsultaSql = "Consultas estadísticas agregadas",
                Resultados = new
                {
                    TotalAlumnos = totalAlumnos,
                    Aprobados = aprobados,
                    Reprobados = reprobados,
                    PromedioGeneral = Math.Round(promedio, 2),
                    MaximaCalificacion = maxCalificacion,
                    MinimaCalificacion = minCalificacion,
                    PorcentajeAprobacion = Math.Round((aprobados * 100.0m) / totalAlumnos, 2),
                    PorcentajeReprobacion = Math.Round((reprobados * 100.0m) / totalAlumnos, 2)                    
                }
            };
        }
    }
}