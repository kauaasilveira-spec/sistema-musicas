using Microsoft.AspNetCore.Mvc;
using MusicasAPI.Dtos;
using MusicasAPI.Interfaces;

namespace MusicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MusicasController : ControllerBase
    {
        private readonly IMusicaRepository _repository;

        // O .NET injeta o repositório automaticamente aqui através da interface
        public MusicasController(IMusicaRepository repository)
        {
            _repository = repository;
        }

        // GET: api/musicas
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var musicas = await _repository.ListarAsync();
            return Ok(musicas);
        }

        // GET: api/musicas/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var musica = await _repository.BuscarPorIdAsync(id);
            if (musica == null) return NotFound(new { mensagem = "Música não encontrada." });
            
            return Ok(musica);
        }

        // POST: api/musicas
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] MusicaDto musicaDto)
        {
            if (musicaDto == null) return BadRequest();

            var novaMusica = await _repository.CadastrarAsync(musicaDto);
            return CreatedAtAction(nameof(GetById), new { id = novaMusica.IdMusica }, novaMusica);
        }

        // PUT: api/musicas/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] MusicaDto musicaDto)
        {
            var atualizou = await _repository.AtualizarAsync(id, musicaDto);
            if (!atualizou) return NotFound(new { mensagem = "Música não encontrada para atualização." });

            return NoContent();
        }

        // DELETE: api/musicas/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var excluiu = await _repository.ExcluirAsync(id);
            if (!excluiu) return NotFound(new { mensagem = "Música não encontrada para exclusão." });

            return NoContent();
        }
    }
}