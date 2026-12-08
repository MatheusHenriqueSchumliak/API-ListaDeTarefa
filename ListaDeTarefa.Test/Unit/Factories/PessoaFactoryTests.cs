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
	}
}
