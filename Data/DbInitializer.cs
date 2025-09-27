using Portal_Inmoviliario.Models;

namespace Portal_Inmoviliario.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (context.Inmuebles.Any()) return;

            var inmuebles = new Inmueble[]
            {
                new Inmueble {
                    Codigo = "APT-BAQ-001", Titulo = "Maciard - Apartamento en Venta en Andalucía, Barranquilla",
                    Tipo = TipoInmueble.Departamento, Ciudad = "Barranquilla", Direccion = "Andalucía, Barranquilla",
                    Dormitorios = 3, Banos = 2, MetrosCuadrados = 80, Precio = 211000000, Activo = true
                },
                new Inmueble {
                    Codigo = "CASA-BOG-001", Titulo = "Pinar de la Fontana - Casa en Venta en El Pino, Bogotá", 
                    Tipo = TipoInmueble.Casa, Ciudad = "Bogotá", Direccion = "El Pino, Bogotá",
                    Dormitorios = 4, Banos = 2, MetrosCuadrados = 58, Precio = 255000000, Activo = true
                },
                new Inmueble {
                    Codigo = "APT-JAM-001", Titulo = "Tangara - Apartamento en Venta en Tangara, Jamundí",
                    Tipo = TipoInmueble.Departamento, Ciudad = "Jamundí", Direccion = "Tangara, Jamundí",
                    Dormitorios = 2, Banos = 2, MetrosCuadrados = 100, Precio = 350000000, Activo = true
                },
                new Inmueble {
                    Codigo = "APT-RION-001", Titulo = "Alojandría - Apartamento en Venta en Alto del Medio, Rio Negro",
                    Tipo = TipoInmueble.Departamento, Ciudad = "Rio Negro", Direccion = "Alto del Medio, Rio Negro", 
                    Dormitorios = 3, Banos = 2, MetrosCuadrados = 54, Precio = 190000000, Activo = true
                }
            };

            context.Inmuebles.AddRange(inmuebles);
            context.SaveChanges();
        }
    }
}