using ListaDeTarefa.Application.DTOs.Tarefa;
using ListaDeTarefa.Application.Interfaces;
using ListaDeTarefa.Application.Interfaces.IRepository;
using ListaDeTarefa.Application.Services;
using ListaDeTarefa.Domain.Entities;
using ListaDeTarefa.Domain.Enumerables;
using Moq;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Services
{
	public class TarefaServiceComplementoTests
	{
		private readonly Mock<ITarefaRepository> _repository = new();
		private readonly Mock<IDespachanteEventos> _despachante = new();
		private readonly TarefaService _service;

		public TarefaServiceComplementoTests()
		{
			_service = new TarefaService(_repository.Object, new Mock<IPessoaRepository>().Object, _despachante.Object);
		}

		[Fact]
		public async Task BuscarPorDescricao_DeveRetornarDto_QuandoExiste()
		{
			var tarefa = Tarefa.Criar("Existente");
			_repository.Setup(r => r.BuscarPorDescricao("Existente")).ReturnsAsync(tarefa);

			var resultado = await _service.BuscarPorDescricao("Existente");

			Assert.NotNull(resultado);
			Assert.Equal("Existente", resultado!.Descricao);
		}

		[Fact]
		public async Task BuscarPorDescricao_DeveRetornarNulo_QuandoNaoExiste()
		{
			_repository.Setup(r => r.BuscarPorDescricao("Inexistente")).ReturnsAsync((Tarefa?)null);

			var resultado = await _service.BuscarPorDescricao("Inexistente");

			Assert.Null(resultado);
		}

		[Fact]
		public async Task Atualizar_DeveConcluirTarefaEDespacharEventos()
		{
			var tarefa = Tarefa.Criar("Original");
			_repository.Setup(r => r.BuscarPorId(tarefa.Id)).ReturnsAsync(tarefa);
			_repository.Setup(r => r.BuscarPorDescricao("Original")).ReturnsAsync(tarefa);
			var dto = new TarefaUpdateDto { Descricao = "Original", Status = (char)StatusTarefa.Concluido };

			await _service.Atualizar(tarefa.Id, dto);

			Assert.Equal(StatusTarefa.Concluido, tarefa.Status);
			Assert.Empty(tarefa.Eventos);
			_repository.Verify(r => r.Atualizar(tarefa), Times.Once);
			_despachante.Verify(d => d.DespacharAsync(It.Is<IEnumerable<ListaDeTarefa.Domain.Events.IEventoDominio>>(e => e.Count() == 1), It.IsAny<CancellationToken>()), Times.Once);
		}
	}
}
