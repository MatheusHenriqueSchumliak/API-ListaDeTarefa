using ListaDeTarefa.Application.DTOs.Pessoa;
using ListaDeTarefa.Application.Interfaces.IRepository;
using ListaDeTarefa.Application.Services;
using ListaDeTarefa.Domain.Entities;
using ListaDeTarefa.Domain.Enumerables;
using Moq;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Services
{
	public class PessoaServiceTests
	{
		private readonly Mock<IPessoaRepository> _repository = new();
		private readonly PessoaService _service;

		public PessoaServiceTests()
		{
			_service = new PessoaService(_repository.Object);
		}

		private static Pessoa CriarPessoa() =>
			Pessoa.Criar("Ana", "Silva", "ana@email.com", "1133334444", "11999999999", DateTimeOffset.UtcNow.AddYears(-30), TipoPessoa.Cliente);

		[Fact]
		public async Task Adicionar_DevePersistirERetornarDto()
		{
			var dto = new PessoaCreateDto
			{
				Nome = "Ana",
				Sobrenome = "Silva",
				Email = "ana@email.com",
				Telefone = "1133334444",
				WhatsApp = "11999999999",
				DataNascimento = DateTimeOffset.UtcNow.AddYears(-30)
			};

			var resultado = await _service.Adicionar(dto);

			Assert.Equal("Ana", resultado.Nome);
			_repository.Verify(r => r.Adicionar(It.Is<Pessoa>(p => p.Email == "ana@email.com")), Times.Once);
		}

		[Fact]
		public async Task Adicionar_DeveLancarExcecao_QuandoDtoInvalido()
		{
			await Assert.ThrowsAsync<ArgumentException>(() => _service.Adicionar(new PessoaCreateDto()));

			_repository.Verify(r => r.Adicionar(It.IsAny<Pessoa>()), Times.Never);
		}

		[Fact]
		public async Task BuscarPorId_DeveRetornarDto_QuandoExiste()
		{
			var pessoa = CriarPessoa();
			_repository.Setup(r => r.BuscarPorId(pessoa.Id)).ReturnsAsync(pessoa);

			var resultado = await _service.BuscarPorId(pessoa.Id);

			Assert.NotNull(resultado);
			Assert.Equal(pessoa.Id, resultado!.Id);
		}

		[Fact]
		public async Task BuscarPorId_DeveRetornarNulo_QuandoNaoExiste()
		{
			var id = Guid.NewGuid();
			_repository.Setup(r => r.BuscarPorId(id)).ReturnsAsync((Pessoa?)null);

			var resultado = await _service.BuscarPorId(id);

			Assert.Null(resultado);
		}

		[Fact]
		public async Task BuscarPorNome_DeveLancarNotImplementedException()
		{
			await Assert.ThrowsAsync<NotImplementedException>(() => _service.BuscarPorNome("Ana"));
		}

		[Fact]
		public async Task BuscarTodos_DeveLancarNotImplementedException()
		{
			await Assert.ThrowsAsync<NotImplementedException>(() => _service.BuscarTodos());
		}

		[Fact]
		public async Task Remover_DeveLancarNotImplementedException()
		{
			await Assert.ThrowsAsync<NotImplementedException>(() => _service.Remover(Guid.NewGuid()));
		}
	}
}
