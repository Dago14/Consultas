namespace Consultas.Models.DTOs
{
    public class ConsultaResultado
    {
        public string ConsultaSql { get; set; } = string.Empty;
        public object? Resultados { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public bool Exito { get; set; } = true;
    }
}
