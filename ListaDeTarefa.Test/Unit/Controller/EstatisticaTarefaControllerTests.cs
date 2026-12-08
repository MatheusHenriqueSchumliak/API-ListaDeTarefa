using ListaDeTarefa.Application.DTOs.EstatisticaTarefa;
using ListaDeTarefa.Application.Interfaces.IService;
using ListaDeTarefa.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Controllers
{
	public class EstatisticaTarefaControllerTests
	{
		private readonly Mock<IEstatisticaTarefaService> _service = new();
		private readonly EstatisticaTarefaController _controller;

		public EstatisticaTarefaControllerTests()
		{
			_controller = new EstatisticaTarefaController(_service.Object);
		}

		[Fact]
		public async Task BuscarPorTarefaId_DeveRetornarBadRequest_QuandoIdVazio()
		{
			var resultado = await _controller.BuscarPorTarefaId(Guid.Empty);

			Assert.IsType<BadRequestObjectResult>(resultado.Result);
		}

		[Fact]
		public async Task BuscarPorTarefaId_DeveRetornarNotFound_QuandoNaoExiste()
		{
			var id = Guid.NewGuid();
			_service.Setup(s => s.BuscarPorTarefaId(id)).ReturnsAsync((EstatisticaTarefaDto?)null);

			var resultado = await _controller.BuscarPorTarefaId(id);

			Assert.IsType<NotFoundResult>(resultado.Result);
		}

		[Fact]
		public async Task BuscarPorTarefaId_DeveRetornarOk_QuandoExiste()
		{
			var id = Guid.NewGuid();
			var dto = new EstatisticaTarefaDto { Id = Guid.NewGuid(), TarefaId = id };
			_service.Setup(s => s.BuscarPorTarefaId(id)).ReturnsAsync(dto);

			var resultado = await _controller.BuscarPorTarefaId(id);

			var ok = Assert.IsType<OkObjectResult>(resultado.Result);
			Assert.Same(dto, ok.Value);
		}
	}
}