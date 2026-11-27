namespace SistemaPeliculas.Infrastructure.Queries
{
    public static class Primero
    {
        // Últimos premios registrados (los más recientes primero),
        // con el título de la película y el nombre del actor
        public static string ultimosPremiosMySql = @"
        Select aw.Id, aw.AwardName, aw.Category, aw.Year,
               aw.MovieId, m.Title AS MovieTitle,
               aw.ActorId, CONCAT(a.FirstName, ' ', a.LastName) AS ActorName,
               aw.Result
        from award aw
        inner join movie m on m.Id = aw.MovieId
        left join actor a  on a.Id = aw.ActorId   -- left join: el actor es opcional
        order by aw.Year desc, aw.Id desc
        limit @Limit";
    }
}
