using ListaDeTarefa.Application.DTOs.Pessoa;
using ListaDeTarefa.Application.Interfaces.IService;
using Microsoft.AspNetCore.Mvc;

namespace ListaDeTarefa.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PessoaController(IPessoaService pessoaService) : ControllerBase
    {
        private readonly IPessoaService _pessoaService = pessoaService;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PessoaDto>>> BuscarTodos()
        {
            var pessoas = await _pessoaService.BuscarTodos();
            return Ok(pessoas);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<PessoaDto>> BuscarPorId(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest("Id inválido.");

            var pessoa = await _pessoaService.BuscarPorId(id);

            if (pessoa == null)
                return NotFound();

            return Ok(pessoa);
        }

        [HttpPost]
        public async Task<ActionResult<PessoaDto>> Adicionar([FromBody] PessoaCreateDto dto)
        {
            if (dto == null)
                return BadRequest("Dados obrigatórios não informados.");

            try
            {
                var pessoa = await _pessoaService.Adicionar(dto);
                return CreatedAtAction(nameof(BuscarPorId), new { id = pessoa.Id }, pessoa);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Atualizar(Guid id, [FromBody] PessoaUpdateDto dto)
        {
            if (id == Guid.Empty)
                return BadRequest("Id inválido.");

            if (dto == null)
                return BadRequest("Dados obrigatórios não informados.");

            try
            {
                await _pessoaService.Atualizar(id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Remover(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest("Id inválido.");

            try
            {
                await _pessoaService.Remover(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
