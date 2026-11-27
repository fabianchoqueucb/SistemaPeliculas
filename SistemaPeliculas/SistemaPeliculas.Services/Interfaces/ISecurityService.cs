using SistemaPeliculas.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaPeliculas.Services.Interfaces
{
    public interface ISecurityService
    {
        Task<Security> GetLoginByCredentials(UserLogin userLogin);
        Task RegisterUser(Security security);
    }

}
