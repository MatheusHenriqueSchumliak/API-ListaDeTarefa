using ListaDeTarefa.Application.DTOs.RelatorioSemanal;
using ListaDeTarefa.Application.Interfaces.IService;
using ListaDeTarefa.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Controllers
{
	public class RelatorioSemanalControllerTests
	{
		private sealed class RelogioFixo(DateTimeOffset agora) : TimeProvider
		{
			public override DateTimeOffset GetUtcNow() => agora;
		}

		private readonly Mock<IRelatorioSemanalService> _service = new();
		private readonly DateTimeOffset _agora = new(2025, 6, 9, 12, 0, 0, TimeSpan.Zero);
		private readonly RelatorioSemanalController _controller;

		public RelatorioSemanalControllerTests()
		{
			_controller = new RelatorioSemanalController(_service.Object, new RelogioFixo(_agora));
		}

		[Fact]
		public async Task Gerar_DeveChamarServicoComHoraAtualERetornarOk()
		{
			var dto = new RelatorioSemanalDto { Id = Guid.NewGuid() };
			_service.Setup(s => s.GerarRelatorioSemanal(_agora)).ReturnsAsync(dto);

			var resultado = await _controller.Gerar();

			var ok = Assert.IsType<OkObjectResult>(resultado.Result);
			Assert.Same(dto, ok.Value);
			_service.Verify(s => s.GerarRelatorioSemanal(_agora), Times.Once);
		}

		[Fact]
		public async Task Ultimo_DeveRetornarNotFound_QuandoNaoExiste()
		{
			_service.Setup(s => s.BuscarUltimo()).ReturnsAsync((RelatorioSemanalDto?)null);

			var resultado = await _controller.Ultimo();

			Assert.IsType<NotFoundResult>(resultado.Result);
		}

		[Fact]
		public async Task Ultimo_DeveRetornarOk_QuandoExiste()
		{
			var dto = new RelatorioSemanalDto { Id = Guid.NewGuid() };
			_service.Setup(s => s.BuscarUltimo()).ReturnsAsync(dto);

			var resultado = await _controller.Ultimo();

			var ok = Assert.IsType<OkObjectResult>(resultado.Result);
			Assert.Same(dto, ok.Value);
		}
	}
}