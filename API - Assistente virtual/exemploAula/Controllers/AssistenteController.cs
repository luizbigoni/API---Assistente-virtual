using exemploAula.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exemploAula.Controllers
{
    [Route("v1/assistants")]
    [ApiController]
    public class AssistenteController : ControllerBase
    {
        public static List<AssistenteResponseDTO> Assistentes { get; set; } = new List<AssistenteResponseDTO>();
        
        [HttpPost]
        public IActionResult CreateAssistant([FromBody] AssistenteRequestDTO assistente)
        {
            if (assistente == null)
            {
                return BadRequest("Assistente inválido.");
            }

            var novoAssistente = new AssistenteResponseDTO
            {
                id = Assistentes.Count > 0 ? Assistentes.Max(a => a.id) + 1 : 1,
                descricao = assistente.descricao,
                instrucoes = assistente.instrucoes
            };

            Assistentes.Add(novoAssistente);

            return CreatedAtAction(nameof(RetrieveAssistant), new { id = novoAssistente.id }, novoAssistente);
        }


        [HttpGet]
        public IActionResult ListAssistants()
        {
            return Ok(Assistentes);
        }


        [HttpGet("{id}")]
        public IActionResult RetrieveAssistant(int id)
        {
            var assistente = Assistentes.FirstOrDefault(a => a.id == id);
            if (assistente == null)
            {
                return NotFound(new { error = new { message = "Assistente não encontrado." } });
            }
            return Ok(assistente);
        }


        [HttpPut("{id}")]
        public IActionResult ModifyAssistant(int id, [FromBody] AssistenteRequestDTO updatedAssistente)
        {
            var assistenteExistente = Assistentes.FirstOrDefault(a => a.id == id);
            if (assistenteExistente == null)
            {
                return NotFound(new { error = new { message = "Assistente não encontrado." } });
            }

            if (!string.IsNullOrEmpty(updatedAssistente.descricao))
            {
                assistenteExistente.descricao = updatedAssistente.descricao;
            }
            if (!string.IsNullOrEmpty(updatedAssistente.instrucoes))
            {
                assistenteExistente.instrucoes = updatedAssistente.instrucoes;
            }
            return Ok(assistenteExistente);
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteAssistant(int id)
        {
            var assistente = Assistentes.FirstOrDefault(a => a.id == id); 
            if (assistente == null)
            {
                return NotFound(new { error = new { message = "Assistente não encontrado." } });
            }

            Assistentes.Remove(assistente);
            return Ok(new { id = id, @object = "assistant.deleted", deleted = true });
        }
    }
}
