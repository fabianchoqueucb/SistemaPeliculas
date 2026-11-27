using SistemaPeliculas.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaPeliculas.Core.DTOs
{
    public class SecurityDto
    {
        public string Name { get; set; }

        public string Login { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }
    }

}
