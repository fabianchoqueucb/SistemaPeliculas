namespace SistemaPeliculas.Core.DTOs
{
    // Respuesta del registro: no incluye la contraseña ni su hash
    public class SecurityResponseDto
    {
        public string Name { get; set; } = null!;

        public string Login { get; set; } = null!;

        public string Role { get; set; } = null!;
    }
}
