using Microsoft.AspNetCore.Mvc;
using Exemplo01.Models;

namespace Exemplo01.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlunoController : ControllerBase
    {
        private static List<DadosAluno> dadosAlunosList = new List<DadosAluno>();
        [HttpGet]
        public IActionResult MensagemInicial()
        {
            return Ok("Bem Vindo");
        }

        [HttpPost]
        [Route("Inserir")]
        public IActionResult Inserir(DadosAluno dados)
        {
            var alunoExiste = dadosAlunosList.Where(a => a.cpf == dados.cpf).FirstOrDefault();

            if (alunoExiste is not null)
            {
                return BadRequest($"Aluno com o cpf {dados.cpf} já existe e não pode ser inserido");
            }

            dadosAlunosList.Add(dados);
            return Ok ($"Aluno com o cpf {dados.nome} inserido com sucesso.");
        }
    }

    
}

