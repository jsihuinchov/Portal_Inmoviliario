using System.ComponentModel.DataAnnotations;

namespace Portal_Inmoviliario.Models
{
    public enum TipoInmueble { Departamento, Casa, Oficina, Local }
    
    public class Inmueble
    {
        public int Id { get; set; }
        
        [Required, MaxLength(50)]
        public string Codigo { get; set; } = string.Empty;
        
        [Required, MaxLength(100)]
        public string Titulo { get; set; } = string.Empty;
        
        public string? Imagen { get; set; }
        
        [Required]
        public TipoInmueble Tipo { get; set; }
        
        [Required, MaxLength(50)]
        public string Ciudad { get; set; } = string.Empty;
        
        [Required, MaxLength(200)]
        public string Direccion { get; set; } = string.Empty;
        
        [Range(0, 10)]
        public int Dormitorios { get; set; }
        
        [Range(1, 10)]
        public int Banos { get; set; }
        
        [Range(1, double.MaxValue)]
        public double MetrosCuadrados { get; set; }
        
        [Range(1, double.MaxValue)]
        public decimal Precio { get; set; }
        
        public bool Activo { get; set; } = true;
    }
}