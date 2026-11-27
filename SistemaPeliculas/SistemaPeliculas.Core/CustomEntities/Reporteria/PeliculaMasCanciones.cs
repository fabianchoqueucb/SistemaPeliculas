namespace SistemaPeliculas.Core.CustomEntities.Reporteria
{
    public class PeliculaMasCanciones
    {
        public int MovieId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public int TotalCanciones { get; set; }
        public int CancionesOriginales { get; set; }
        public int CancionesLicenciadas { get; set; }
    }
}
