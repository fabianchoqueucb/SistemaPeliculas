namespace SistemaPeliculas.Infrastructure.Queries
{
    public static class Reportes
    {
        // a. Actores con más premios ganados (award + movie_cast + actor)
        //    Solo cuenta premios del actor por películas en las que está en el reparto
        public static string actoresMasPremiadosMySql = @"
            SELECT a.Id AS ActorId,
                   CONCAT(a.FirstName, ' ', a.LastName) AS NombreCompleto,
                   CAST(SUM(CASE WHEN aw.Result = 'Ganador'  THEN 1 ELSE 0 END) AS SIGNED) AS PremiosGanados,
                   CAST(SUM(CASE WHEN aw.Result = 'Nominado' THEN 1 ELSE 0 END) AS SIGNED) AS Nominaciones,
                   COUNT(DISTINCT aw.MovieId) AS PeliculasPremiadas
            FROM actor a
            INNER JOIN movie_cast mc ON mc.ActorId = a.Id
            INNER JOIN award aw      ON aw.ActorId = a.Id
                                    AND aw.MovieId = mc.MovieId   -- premio por una película de su reparto
            GROUP BY a.Id, a.FirstName, a.LastName
            HAVING PremiosGanados > 0
            ORDER BY PremiosGanados DESC, Nominaciones DESC, a.Id ASC
            LIMIT @Limit;";

        // b. Películas con más canciones en su banda sonora
        public static string peliculasMasCancionesMySql = @"
            SELECT m.Id    AS MovieId,
                   m.Title AS Titulo,
                   COUNT(s.Id) AS TotalCanciones,
                   CAST(SUM(CASE WHEN s.TrackType = 'Original'   THEN 1 ELSE 0 END) AS SIGNED) AS CancionesOriginales,
                   CAST(SUM(CASE WHEN s.TrackType = 'Licenciada' THEN 1 ELSE 0 END) AS SIGNED) AS CancionesLicenciadas
            FROM movie m
            INNER JOIN soundtrack s ON s.MovieId = m.Id
            GROUP BY m.Id, m.Title
            ORDER BY TotalCanciones DESC, m.Id ASC
            LIMIT @Limit;";

        // c. Países con más locaciones de rodaje y cuántas películas se filmaron en cada uno
        public static string paisesLocacionesMySql = @"
            SELECT fl.Country                 AS Pais,
                   COUNT(fl.Id)               AS TotalLocaciones,
                   COUNT(DISTINCT fl.MovieId) AS TotalPeliculas
            FROM filming_location fl
            GROUP BY fl.Country
            ORDER BY TotalLocaciones DESC, TotalPeliculas DESC, fl.Country ASC
            LIMIT @Limit;";
    }
}
