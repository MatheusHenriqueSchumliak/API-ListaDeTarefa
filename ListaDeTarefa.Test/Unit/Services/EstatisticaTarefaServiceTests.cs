using ListaDeTarefa.Application.Interfaces.IRepository;
using ListaDeTarefa.Application.Services;
using ListaDeTarefa.Domain.Entities;
using Moq;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Services
{
	public class EstatisticaTarefaServiceTests
	{
		private readonly Mock<IEstatisticaTarefaRepository> _repository = new();
		private readonly EstatisticaTarefaService _service;

		public EstatisticaTarefaServiceTests()
		{
			_service = new EstatisticaTarefaService(_repository.Object);
		}

		[Fact]
		public async Task BuscarPorTarefaId_DeveRetornarDto_QuandoExiste()
		{
			var tarefaId = Guid.NewGuid();
			var conclusao = DateTimeOffset.UtcNow;
			var estatistica = EstatisticaTarefa.Criar(tarefaId, null, conclusao.AddMinutes(-10), conclusao);
			_repository.Setup(r => r.BuscarPorTarefaId(tarefaId)).ReturnsAsync(estatistica);

			var resultado = await _service.BuscarPorTarefaId(tarefaId);

			Assert.NotNull(resultado);
			Assert.Equal(tarefaId, resultado!.TarefaId);
		}

		[Fact]
		public async Task BuscarPorTarefaId_DeveRetornarNulo_QuandoNaoExiste()
		{
			var tarefaId = Guid.NewGuid();
			_repository.Setup(r => r.BuscarPorTarefaId(tarefaId)).ReturnsAsync((EstatisticaTarefa?)null);

			var resultado = await _service.BuscarPorTarefaId(tarefaId);

			Assert.Null(resultado);
		}
	}
}
