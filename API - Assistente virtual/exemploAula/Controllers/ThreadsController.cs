using exemploAula.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exemploAula.Controllers
{
    [Route("v1/threads")]
    [ApiController]
    public class ThreadsController : ControllerBase
    {
        public static List<ThreadResponseDTO> Threads { get; set; } = new List<ThreadResponseDTO>();

        [HttpPost]
        public IActionResult CreateThread([FromBody] ThreadRequestDTO thread)
        {
            if (thread == null)
                return BadRequest("Thread inválida.");

            var novaThread = new ThreadResponseDTO
            {
                id = Threads.Count > 0 ? Threads.Max(t => t.id) + 1 : 1,
                objetivo = thread.objetivo,
                //mensagem = thread.mensagem
            };

            Threads.Add(novaThread);
            return CreatedAtAction(nameof(RetrieveThread), new { id = novaThread.id }, novaThread);
        }


        [HttpGet("{id}")]
        public IActionResult RetrieveThread(int id)
        {
            var thread = Threads.FirstOrDefault(t => t.id == id);
            if (thread == null)
            {
                return NotFound(new { error = new { message = "Thread não encontrada." } });
            }
            return Ok(thread);
        }


        [HttpPut("{id}")]
        public IActionResult ModifyThread(int id, [FromBody] ThreadRequestDTO updatedThread)
        {
            var threadExistente = Threads.FirstOrDefault(t => t.id == id);
            if (threadExistente == null)
                return NotFound(new { error = new { message = "Thread não encontrada." } });

            if (!string.IsNullOrEmpty(updatedThread.objetivo))
                threadExistente.objetivo = updatedThread.objetivo;
            if (!string.IsNullOrEmpty(updatedThread.mensagem))
                threadExistente.mensagem = updatedThread.mensagem;

            return Ok(threadExistente);
        }



        [HttpPost("{threadId}/messages")]
        public IActionResult CreateMessage(int threadId, [FromBody] MessageRequestDTO mensagem)
        {
            var thread = Threads.FirstOrDefault(t => t.id == threadId);
            if (thread == null)
                return NotFound(new { error = new { message = "Thread não encontrada." } });

            var novaMensagem = new MessageResponseDTO
            {
                id = thread.messages.Count > 0 ? thread.messages.Max(m => m.id) + 1 : 1,
                conteudo = mensagem.conteudo
            };

            thread.messages.Add(novaMensagem);

            return CreatedAtAction(nameof(GetMessage), new { threadId = threadId, messageId = novaMensagem.id }, novaMensagem);
        }

        [HttpGet("{threadId}/messages")]
        public IActionResult ListMessages(int threadId)
        {
            var thread = Threads.FirstOrDefault(t => t.id == threadId);
            if (thread == null)
                return NotFound(new { error = new { message = "Thread não encontrada." } });

            return Ok(thread.messages);
        }

        [HttpGet("{threadId}/messages/{messageId}")]
        public IActionResult GetMessage(int threadId, int messageId)
        {
            var thread = Threads.FirstOrDefault(t => t.id == threadId);
            if (thread == null)
                return NotFound(new { error = new { message = "Thread não encontrada." } });

            var message = thread.messages.FirstOrDefault(m => m.id == messageId);
            if (message == null)
                return NotFound(new { error = new { message = "Mensagem não encontrada." } });

            return Ok(message);
        }
    }
}
