namespace Portal_Inmoviliario.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public int InmuebleId { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime FechaExpiracion { get; set; }
    }
}