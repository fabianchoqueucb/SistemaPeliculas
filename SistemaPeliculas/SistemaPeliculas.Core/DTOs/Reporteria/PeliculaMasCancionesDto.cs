namespace SistemaPeliculas.Core.DTOs.Reporteria
{
    public class PeliculaMasCancionesDto
    {
        public string Titulo { get; set; } = string.Empty;
        public int TotalCanciones { get; set; }
        public int CancionesOriginales { get; set; }
        public int CancionesLicenciadas { get; set; }
    }
}
