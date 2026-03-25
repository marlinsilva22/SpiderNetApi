using Microsoft.AspNetCore.Mvc;
using SpiderNetApi.Models;

namespace SpiderNetApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MissoesController : ControllerBase
    {
        // Simulando banco de dados
        private static List<MissaoAranha> missoes = new List<MissaoAranha>();

        // GET: api/missoes
        [HttpGet]
        public ActionResult<List<MissaoAranha>> Get()
        {
            return Ok(missoes);
        }

        // POST: api/missoes
        [HttpPost]
        public ActionResult Post([FromBody] MissaoAranha novaMissao)
        {
            // Validação do nível de perigo
            if (novaMissao.NivelPerigo < 1 || novaMissao.NivelPerigo > 10)
            {
                return BadRequest("O nível de perigo deve ser entre 1 e 10.");
            }

            missoes.Add(novaMissao);
            return Created("", novaMissao);
        }
    }
}