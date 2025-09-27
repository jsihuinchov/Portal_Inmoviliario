using System.ComponentModel.DataAnnotations;

namespace Portal_Inmoviliario.Models
{
    public enum EstadoVisita { Solicitada, Confirmada, Cancelada }
    
    public class Visita
    {
        public int Id { get; set; }
        public int InmuebleId { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EstadoVisita Estado { get; set; } = EstadoVisita.Solicitada;
        public string? Notas { get; set; }
    }
}