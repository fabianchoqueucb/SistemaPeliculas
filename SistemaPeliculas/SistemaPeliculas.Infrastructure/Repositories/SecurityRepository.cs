using Microsoft.EntityFrameworkCore;
using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Infrastructure.Data;

namespace SistemaPeliculas.Infrastructure.Repositories
{
    public class SecurityRepository : BaseRepository<Security>, ISecurityRepository
    {
        public SecurityRepository(PeliculasContext context) : base(context) { }

        public async Task<Security> GetLoginByCredentials(UserLogin login)
        {
            // En el repositorio NO se valida el password: se busca solo por Login
            // y el hash se comprueba con IPasswordService en el TokenController
            return await _entities.FirstOrDefaultAsync(x => x.Login == login.User);
        }
    }
}
