using ListaDeTarefa.Application.DTOs.Pessoa;
using ListaDeTarefa.Application.Factories;
using ListaDeTarefa.Domain.Entities;
using ListaDeTarefa.Domain.Enumerables;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Factories
{
	public class PessoaFactoryTests
	{
		private static readonly DateTimeOffset _nascimento = new(1990, 5, 20, 0, 0, 0, TimeSpan.Zero);

		[Fact]
		public void EntidadeParaDto_DeveMapearTodosOsCampos()
		{
			var pessoa = Pessoa.Criar("Ana", "Silva", "ana@email.com", "1133334444", "11999999999", _nascimento, TipoPessoa.Cliente);

			var dto = PessoaFactory.EntidadeParaDto(pessoa);

			Assert.Equal(pessoa.Id, dto.Id);
			Assert.Equal("Ana", dto.Nome);
			Assert.Equal("Silva", dto.Sobrenome);
			Assert.Equal("ana@email.com", dto.Email);
			Assert.Equal("1133334444", dto.Telefone);
			Assert.Equal("11999999999", dto.WhatsApp);
			Assert.Equal(_nascimento, dto.DataNascimento);
		}

		[Fact]
		public void CreateDtoParaEntidade_DeveCriarPessoaDoTipoCliente()
		{
			var dto = new PessoaCreateDto
			{
				Id = Guid.NewGuid(),
				Nome = "Ana",
				Sobrenome = "Silva",
				Email = "ana@email.com",
				Telefone = "1133334444",
				WhatsApp = "11999999999",
				DataNascimento = _nascimento
			};

			var pessoa = PessoaFactory.CreateDtoParaEntidade(dto);

			Assert.Equal("Ana", pessoa.Nome);
			Assert.Equal("Silva", pessoa.Sobrenome);
			Assert.Equal("ana@email.com", pessoa.Email);
			Assert.Equal("1133334444", pessoa.Telefone);
			Assert.Equal("11999999999", pessoa.WhatsApp);
			Assert.Equal(_nascimento, pessoa.DataNascimento);
			Assert.Equal(TipoPessoa.Cliente, pessoa.TipoPessoa);
		}

		[Fact]
		public void CreateDtoParaEntidade_DeveLancarExcecao_QuandoDtoInvalido()
		{
			Assert.Throws<ArgumentException>(() => PessoaFactory.CreateDtoParaEntidade(new PessoaCreateDto()));
		}

		[Fact]
		public void UpdateDtoParaEntidade_DeveAplicarDadosSemAlterarTipoEId()
		{
			var pessoa = Pessoa.Criar("Ana", "Silva", "ana@email.com", "1133334444", "11999999999", _nascimento, TipoPessoa.Profissional);
			var id = pessoa.Id;
			var novoNascimento = new DateTimeOffset(1995, 3, 10, 0, 0, 0, TimeSpan.Zero);
			var dto = new PessoaUpdateDto
			{
				Nome = "Bia",
				Sobrenome = "Souza",
				Email = "bia@email.com",
				Telefone = "1144445555",
				WhatsApp = "11888888888",
				DataNascimento = novoNascimento
			};

			PessoaFactory.UpdateDtoParaEntidade(pessoa, dto);

			Assert.Equal(id, pessoa.Id);
			Assert.Equal("Bia", pessoa.Nome);
			Assert.Equal("Souza", pessoa.Sobrenome);
			Assert.Equal("bia@email.com", pessoa.Email);
			Assert.Equal("1144445555", pessoa.Telefone);
			Assert.Equal("11888888888", pessoa.WhatsApp);
			Assert.Equal(novoNascimento, pessoa.DataNascimento);
			Assert.Equal(TipoPessoa.Profissional, pessoa.TipoPessoa);
		}

		[Fact]
		public void UpdateDtoParaEntidade_DeveLancarExcecao_QuandoDtoInvalido()
		{
			var pessoa = Pessoa.Criar("Ana", "Silva", "ana@email.com", "1133334444", "11999999999", _nascimento, TipoPessoa.Cliente);

			Assert.Throws<ArgumentException>(() => PessoaFactory.UpdateDtoParaEntidade(pessoa, new PessoaUpdateDto()));
		}
	}
}
