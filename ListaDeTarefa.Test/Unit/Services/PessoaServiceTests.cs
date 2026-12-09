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
		public async Task BuscarPorNome_DeveRetornarDto_IgnorandoMaiusculas()
		{
			_repository.Setup(r => r.BuscarTodos()).ReturnsAsync([CriarPessoa()]);

			var resultado = await _service.BuscarPorNome("ANA");

			Assert.NotNull(resultado);
			Assert.Equal("Ana", resultado!.Nome);
		}

		[Fact]
		public async Task BuscarPorNome_DeveRetornarNulo_QuandoNaoExiste()
		{
			_repository.Setup(r => r.BuscarTodos()).ReturnsAsync([CriarPessoa()]);

			Assert.Null(await _service.BuscarPorNome("Bruno"));
		}

		[Fact]
		public async Task BuscarTodos_DeveRetornarTodasAsPessoas()
		{
			_repository.Setup(r => r.BuscarTodos()).ReturnsAsync([CriarPessoa(), CriarPessoa()]);

			var resultado = await _service.BuscarTodos();

			Assert.Equal(2, resultado.Count());
		}

		[Fact]
		public async Task Remover_DeveRemoverPessoa_QuandoExiste()
		{
			var pessoa = CriarPessoa();
			_repository.Setup(r => r.BuscarPorId(pessoa.Id)).ReturnsAsync(pessoa);

			await _service.Remover(pessoa.Id);

			_repository.Verify(r => r.Remover(pessoa), Times.Once);
		}

		[Fact]
		public async Task Remover_DeveLancarExcecao_QuandoNaoExiste()
		{
			var id = Guid.NewGuid();
			_repository.Setup(r => r.BuscarPorId(id)).ReturnsAsync((Pessoa?)null);

			await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.Remover(id));
			_repository.Verify(r => r.Remover(It.IsAny<Pessoa>()), Times.Never);
		}

		[Fact]
		public async Task Atualizar_DeveAtualizarPessoa_QuandoExiste()
		{
			var pessoa = CriarPessoa();
			_repository.Setup(r => r.BuscarPorId(pessoa.Id)).ReturnsAsync(pessoa);
			var dto = new PessoaUpdateDto
			{
				Nome = "Bia",
				Sobrenome = "Souza",
				Email = "bia@email.com",
				Telefone = "1144445555",
				WhatsApp = "11888888888",
				DataNascimento = DateTimeOffset.UtcNow.AddYears(-25)
			};

			await _service.Atualizar(pessoa.Id, dto);

			Assert.Equal("Bia", pessoa.Nome);
			Assert.Equal("bia@email.com", pessoa.Email);
			Assert.NotNull(pessoa.DataAtualizacao);
			_repository.Verify(r => r.Atualizar(pessoa), Times.Once);
		}

		[Fact]
		public async Task Atualizar_DeveLancarExcecao_QuandoNaoExiste()
		{
			var id = Guid.NewGuid();
			_repository.Setup(r => r.BuscarPorId(id)).ReturnsAsync((Pessoa?)null);

			await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.Atualizar(id, new PessoaUpdateDto()));
			_repository.Verify(r => r.Atualizar(It.IsAny<Pessoa>()), Times.Never);
		}

		[Fact]
		public async Task Atualizar_DeveLancarArgumentException_QuandoDadosInvalidos()
		{
			var pessoa = CriarPessoa();
			_repository.Setup(r => r.BuscarPorId(pessoa.Id)).ReturnsAsync(pessoa);

			await Assert.ThrowsAsync<ArgumentException>(() => _service.Atualizar(pessoa.Id, new PessoaUpdateDto()));
			_repository.Verify(r => r.Atualizar(It.IsAny<Pessoa>()), Times.Never);
		}
	}
}
