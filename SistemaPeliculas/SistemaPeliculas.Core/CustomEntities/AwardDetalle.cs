namespace SistemaPeliculas.Core.CustomEntities
{
    /// <summary>
    /// Resultado del query Dapper de premios: además de las columnas de award
    /// trae el título de la película y el nombre del actor (JOIN con movie y actor).
    /// </summary>
    public class AwardDetalle
    {
        public int Id { get; set; }
        public string AwardName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Year { get; set; }
        public int MovieId { get; set; }
        public string? MovieTitle { get; set; }
        public int? ActorId { get; set; }
        public string? ActorName { get; set; }
        public string Result { get; set; } = string.Empty;
    }
}
