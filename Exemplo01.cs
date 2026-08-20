using Microsoft.AspNetCore.Mvc;

namespace Exemplo01.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlunoController : ControllerBase
    {
        [HttpGet]
        public IActionResult MensagemInicial()
        {
            return Ok("Bem Vindo");
        }
    }
}