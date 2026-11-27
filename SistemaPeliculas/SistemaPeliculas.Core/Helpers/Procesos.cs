using System.Globalization;

namespace SistemaPeliculas.Core.Helpers
{
    public class Procesos
    {
        public static string ParseFechaFlexible(string? fechaTexto)
        {
            if (fechaTexto is null)
                return null;

            // Reemplaza espacio especial "a. m." (con espacio NO estándar)
            fechaTexto = fechaTexto.Replace(" ", " ").Trim();

            // Define los formatos posibles
            string[] formatos = new[]
            {
            //Solo Fecha dd/mm/yyyy
            "d-M-yyyy",                 // 12 horas con a. m. / p. m.
            "dd-MM-yyyy",               // otra versión con 12h

            //Fecha y hora dd/mm/yyyy
            "d-M-yyyy h:mm:ss tt",      // 12 horas con a. m. / p. m.
            "d-M-yyyy H:mm:ss",         // 24 horas
            "d-M-yyyy HH:mm:ss",        // 24 horas (doble dígito en hora)
            "dd-MM-yyyy HH:mm:ss",      // alternativa más común en servidores
            "dd-MM-yyyy h:mm:ss tt",    // otra versión con 12h

            //Solo Fecha mm/dd/yyyy
            "M-d-yyyy",                 // 12 horas con a. m. / p. m.
            "MM-dd-yyyy",               // otra versión con 12h

            "M-d-yyyy h:mm:ss tt",      // 12 horas con a. m. / p. m.
            "M-d-yyyy H:mm:ss",         // 24 horas
            "M-d-yyyy HH:mm:ss",        // 24 horas (doble dígito en hora)
            "MM-dd-yyyy HH:mm:ss",      // alternativa más común en servidores
            "MM-dd-yyyy h:mm:ss tt"     // otra versión con 12h
        };

            var cultura = new CultureInfo("es-BO"); // o "es-ES" según el origen

            foreach (var formato in formatos)
            {
                if (DateTime.TryParseExact(fechaTexto, formato, cultura, DateTimeStyles.None, out DateTime resultado))
                {
                    return resultado.ToString("dd/MM/yyyy");
                }
            }

            // Si ninguno funcionó
            Console.WriteLine("Fecha no válida: " + fechaTexto);
            return null;
        }

        /// <summary>
        /// Una categoría de premio es de actuación si contiene "Actor" o "Actriz"
        /// (ej: "Mejor Actor", "Mejor Actriz de Reparto"). La usan Premios y Reparto.
        /// </summary>
        public static bool EsCategoriaActuacion(string? category)
        {
            if (string.IsNullOrWhiteSpace(category)) return false;

            return category.Contains("Actor", StringComparison.OrdinalIgnoreCase)
                || category.Contains("Actriz", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Convierte la duración de una película con formato "#h #m" (ej: "2h 55m") a minutos (175).
        /// Devuelve null si el texto no tiene un formato válido.
        /// </summary>
        public static int? ConvertirDuracionPeliculaAMinutos(string? length)
        {
            if (string.IsNullOrWhiteSpace(length)) return null;

            int total = 0;
            var partes = length.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var parte in partes)
            {
                // Cada parte termina en "h" (horas) o "m" (minutos)
                if (!int.TryParse(parte.Substring(0, parte.Length - 1), out int valor) || valor < 0)
                    return null;

                if (parte.EndsWith("h"))
                    total += valor * 60;
                else if (parte.EndsWith("m"))
                    total += valor;
                else
                    return null;
            }

            return total;
        }

        /// <summary>
        /// Convierte la duración de una canción con formato "m:ss" (ej: "3:38") a segundos (218).
        /// Devuelve null si el texto no tiene un formato válido.
        /// </summary>
        public static int? ConvertirDuracionCancionASegundos(string? duration)
        {
            if (string.IsNullOrWhiteSpace(duration)) return null;

            var partes = duration.Trim().Split(':');
            if (partes.Length != 2 || partes[1].Length != 2)
                return null;

            if (!int.TryParse(partes[0], out int minutos) || minutos < 0)
                return null;

            if (!int.TryParse(partes[1], out int segundos) || segundos < 0 || segundos > 59)
                return null;

            return minutos * 60 + segundos;
        }
    }
}
