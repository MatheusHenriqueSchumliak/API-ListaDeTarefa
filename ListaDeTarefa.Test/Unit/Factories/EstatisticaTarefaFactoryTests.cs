using ListaDeTarefa.Application.Factories;
using ListaDeTarefa.Domain.Entities;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Factories
{
	public class EstatisticaTarefaFactoryTests
	{
		[Fact]
		public void EntidadeParaDto_DeveMapearTodosOsCampos()
		{
			var pessoaId = Guid.NewGuid();
			var conclusao = DateTimeOffset.UtcNow;
			var estatistica = EstatisticaTarefa.Criar(Guid.NewGuid(), pessoaId, conclusao.AddMinutes(-45), conclusao);

			var dto = EstatisticaTarefaFactory.EntidadeParaDto(estatistica);

			Assert.Equal(estatistica.Id, dto.Id);
			Assert.Equal(estatistica.TarefaId, dto.TarefaId);
			Assert.Equal(pessoaId, dto.PessoaId);
			Assert.Equal(estatistica.DataConclusao, dto.DataConclusao);
			Assert.Equal(estatistica.DuracaoEmMinutos, dto.DuracaoEmMinutos);
		}
	}
}
