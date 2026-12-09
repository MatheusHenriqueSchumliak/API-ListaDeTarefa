using ListaDeTarefa.Domain.Entities;
using ListaDeTarefa.Domain.Enumerables;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Entities
{
	public class PessoaTests
	{
		private static readonly DateTimeOffset _nascimento = new(1990, 1, 1, 0, 0, 0, TimeSpan.Zero);

		[Fact]
		public void Criar_DeveRetornarPessoaComDadosInformados()
		{
			var pessoa = Pessoa.Criar("Ana", "Silva", "ana@email.com", "1133334444", "11999999999", _nascimento, TipoPessoa.Profissional);

			Assert.Equal("Ana", pessoa.Nome);
			Assert.Equal("Silva", pessoa.Sobrenome);
			Assert.Equal("ana@email.com", pessoa.Email);
			Assert.Equal("1133334444", pessoa.Telefone);
			Assert.Equal("11999999999", pessoa.WhatsApp);
			Assert.Equal(_nascimento, pessoa.DataNascimento);
			Assert.Equal(TipoPessoa.Profissional, pessoa.TipoPessoa);
			Assert.Empty(pessoa.Tarefas);
		}

		[Fact]
		public void ConstrutorPadrao_DeveInicializarTextosVazios()
		{
			var pessoa = new Pessoa();

			Assert.Equal(string.Empty, pessoa.Nome);
			Assert.Equal(string.Empty, pessoa.Sobrenome);
			Assert.Equal(string.Empty, pessoa.Email);
			Assert.Equal(string.Empty, pessoa.Telefone);
			Assert.Equal(string.Empty, pessoa.WhatsApp);
		}

		[Theory]
		[InlineData("", "Silva", "a@a.com", "1", "1", "nome")]
		[InlineData("Ana", " ", "a@a.com", "1", "1", "sobrenome")]
		[InlineData("Ana", "Silva", "", "1", "1", "email")]
		[InlineData("Ana", "Silva", "a@a.com", "  ", "1", "telefone")]
		[InlineData("Ana", "Silva", "a@a.com", "1", "", "whatsapp")]
		public void Criar_DeveLancarExcecao_QuandoCampoObrigatorioVazio(string nome, string sobrenome, string email, string telefone, string whatsapp, string parametro)
		{
			var excecao = Assert.Throws<ArgumentException>(() =>
				Pessoa.Criar(nome, sobrenome, email, telefone, whatsapp, _nascimento, TipoPessoa.Cliente));

			Assert.Equal(parametro, excecao.ParamName);
		}

		[Fact]
		public void Atualizar_DeveAlterarDadosEDefinirDataAtualizacao()
		{
			var pessoa = Pessoa.Criar("Ana", "Silva", "ana@email.com", "1133334444", "11999999999", _nascimento, TipoPessoa.Profissional);
			var novoNascimento = new DateTimeOffset(1995, 3, 10, 0, 0, 0, TimeSpan.Zero);

			pessoa.Atualizar("Bia", "Souza", "bia@email.com", "1144445555", "11888888888", novoNascimento);

			Assert.Equal("Bia", pessoa.Nome);
			Assert.Equal("Souza", pessoa.Sobrenome);
			Assert.Equal("bia@email.com", pessoa.Email);
			Assert.Equal("1144445555", pessoa.Telefone);
			Assert.Equal("11888888888", pessoa.WhatsApp);
			Assert.Equal(novoNascimento, pessoa.DataNascimento);
			Assert.Equal(TipoPessoa.Profissional, pessoa.TipoPessoa);
			Assert.NotNull(pessoa.DataAtualizacao);
		}

		[Theory]
		[InlineData("", "Silva", "a@a.com", "1", "1", "nome")]
		[InlineData("Ana", " ", "a@a.com", "1", "1", "sobrenome")]
		[InlineData("Ana", "Silva", "", "1", "1", "email")]
		[InlineData("Ana", "Silva", "a@a.com", "  ", "1", "telefone")]
		[InlineData("Ana", "Silva", "a@a.com", "1", "", "whatsapp")]
		public void Atualizar_DeveLancarExcecaoEManterDados_QuandoCampoObrigatorioVazio(string nome, string sobrenome, string email, string telefone, string whatsapp, string parametro)
		{
			var pessoa = Pessoa.Criar("Ana", "Silva", "ana@email.com", "1133334444", "11999999999", _nascimento, TipoPessoa.Cliente);

			var excecao = Assert.Throws<ArgumentException>(() =>
				pessoa.Atualizar(nome, sobrenome, email, telefone, whatsapp, _nascimento.AddYears(1)));

			Assert.Equal(parametro, excecao.ParamName);
			Assert.Equal("ana@email.com", pessoa.Email);
			Assert.Equal(_nascimento, pessoa.DataNascimento);
			Assert.Null(pessoa.DataAtualizacao);
		}
	}
}
