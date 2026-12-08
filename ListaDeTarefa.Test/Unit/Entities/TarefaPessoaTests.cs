using ListaDeTarefa.Domain.Entities;
using ListaDeTarefa.Domain.Enumerables;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Entities
{
	public class TarefaPessoaTests
	{
		[Fact]
		public void RemoverPessoa_DeveLimparPessoaEAtualizarData()
		{
			var tarefa = Tarefa.Criar("Minha tarefa");
			var pessoa = Pessoa.Criar("Ana", "Silva", "ana@email.com", "11999999999", "11999999999", DateTimeOffset.UtcNow.AddYears(-30), TipoPessoa.Cliente);
			tarefa.AtribuirPessoa(pessoa);

			tarefa.RemoverPessoa();

			Assert.Null(tarefa.Pessoa);
			Assert.Null(tarefa.PessoaId);
			Assert.NotNull(tarefa.DataAtualizacao);
		}

		[Fact]
		public void AtribuirPessoa_DeveDefinirPessoaEPessoaId()
		{
			var tarefa = Tarefa.Criar("Minha tarefa");
			var pessoa = Pessoa.Criar("Ana", "Silva", "ana@email.com", "11999999999", "11999999999", DateTimeOffset.UtcNow.AddYears(-30), TipoPessoa.Cliente);

			tarefa.AtribuirPessoa(pessoa);

			Assert.Same(pessoa, tarefa.Pessoa);
			Assert.Equal(pessoa.Id, tarefa.PessoaId);
		}

		[Fact]
		public void ConstrutorPadrao_DeveInicializarDescricaoVazia()
		{
			Assert.Equal(string.Empty, new Tarefa().Descricao);
		}
	}
}
