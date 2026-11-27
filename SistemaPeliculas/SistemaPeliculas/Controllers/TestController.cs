using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPeliculas.Core.Enums;

namespace SistemaPeliculas.Api.Controllers
{
    // Controller de prueba protegido por rol (como el TestController del docente)
    [Authorize(Roles = nameof(RoleType.Consumer))]
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        public TestController()
        {

        }

        [HttpGet()]
        public async Task<IActionResult> GetTest()
        {
            Dictionary<string, string> dic = new Dictionary<string, string>();
            dic.Add("Saludo", "hola");

            return Ok(dic);
        }
    }
}
