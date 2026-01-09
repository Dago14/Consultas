using Consultas.Services;
using Microsoft.AspNetCore.Mvc;

namespace Consultas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        private readonly ConsultasService _consultasService;

        public HomeController(ConsultasService consultasService)
        {
            _consultasService = consultasService;
        }

        [HttpGet("alumnos")]
        public IActionResult GetAllAlumnos()
        {
            return Ok(_consultasService.GetAllAlumnos());
        }

        [HttpGet("aprobados")]
        public IActionResult GetAlumnosAprobados()
        {
            return Ok(_consultasService.GetAlumnosAprobados());
        }

        [HttpGet("reprobados")]
        public IActionResult GetAlumnosReprobados()
        {
            return Ok(_consultasService.GetAlumnosReprobados());
        }

        [HttpGet("count")]
        public IActionResult GetCountAlumnos()
        {
            return Ok(_consultasService.GetCountAlumnos());
        }

        [HttpGet("orderby")]
        public IActionResult GetAlumnosOrderBy()
        {
            return Ok(_consultasService.GetAlumnosOrderBy());
        }

        [HttpGet("where/{id}")]
        public IActionResult GetAlumnoById(int id)
        {
            return Ok(_consultasService.GetAlumnoById(id));
        }

        [HttpGet("estadisticas")]
        public IActionResult GetEstadisticas()
        {
            return Ok(_consultasService.GetEstadisticas());
        }
    }
}