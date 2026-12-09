using ListaDeTarefa.Application.Interfaces.IRepository;
using ListaDeTarefa.Application.Interfaces.IService;
using ListaDeTarefa.Application.DTOs.Pessoa;
using ListaDeTarefa.Application.Factories;

namespace ListaDeTarefa.Application.Services
{
	public class PessoaService(IPessoaRepository pessoaRepository) : IPessoaService
	{
		#region Construtor
		private readonly IPessoaRepository _pessoaRepository = pessoaRepository;
		#endregion Construtor

		public async Task<PessoaDto> Adicionar(PessoaCreateDto createDto)
		{
			var pessoa = PessoaFactory.CreateDtoParaEntidade(createDto);
			await _pessoaRepository.Adicionar(pessoa);
			return PessoaFactory.EntidadeParaDto(pessoa);
		}

		public async Task<PessoaDto?> BuscarPorId(Guid id)
		{
			var pessoa = await _pessoaRepository.BuscarPorId(id);
			return pessoa is null ? null : PessoaFactory.EntidadeParaDto(pessoa);
		}

		public async Task<PessoaDto?> BuscarPorNome(string nome)
		{
			var pessoas = await _pessoaRepository.BuscarTodos();
			var pessoa = pessoas.FirstOrDefault(p => string.Equals(p.Nome, nome, StringComparison.OrdinalIgnoreCase));
			return pessoa is null ? null : PessoaFactory.EntidadeParaDto(pessoa);
		}

		public async Task<IEnumerable<PessoaDto>> BuscarTodos()
		{
			var pessoas = await _pessoaRepository.BuscarTodos();
			return pessoas.Select(PessoaFactory.EntidadeParaDto).ToList();
		}

		public async Task Atualizar(Guid id, PessoaUpdateDto updateDto)
		{
			var pessoa = await _pessoaRepository.BuscarPorId(id);
			if (pessoa is null)
				throw new KeyNotFoundException("Pessoa não encontrada.");

			PessoaFactory.UpdateDtoParaEntidade(pessoa, updateDto);
			await _pessoaRepository.Atualizar(pessoa);
		}

		public async Task Remover(Guid id)
		{
			var pessoa = await _pessoaRepository.BuscarPorId(id);
			if (pessoa is null)
				throw new KeyNotFoundException("Pessoa não encontrada.");

			await _pessoaRepository.Remover(pessoa);
		}
	}
}
