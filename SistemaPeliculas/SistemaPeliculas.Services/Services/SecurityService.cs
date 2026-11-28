using SistemaPeliculas.Core.Entities;
using SistemaPeliculas.Core.Exceptions;
using SistemaPeliculas.Core.Interfaces;
using SistemaPeliculas.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaPeliculas.Services.Services
{
    public class SecurityService : ISecurityService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SecurityService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Security> GetLoginByCredentials(UserLogin userLogin)
        {
            return await _unitOfWork.SecurityRepository.GetLoginByCredentials(userLogin);
        }

        public async Task RegisterUser(Security security)
        {
            //1. El login no puede repetirse
            var existing = await _unitOfWork.SecurityRepository
                .GetLoginByCredentials(new UserLogin { User = security.Login });
            if (existing != null)
                throw new BusinessException($"Ya existe un usuario con el login '{security.Login}'");

            await _unitOfWork.SecurityRepository.Add(security);
            await _unitOfWork.SaveChangesAsync();
        }
    }

}
