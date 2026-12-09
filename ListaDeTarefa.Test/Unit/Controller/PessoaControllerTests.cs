using ListaDeTarefa.Application.DTOs.Pessoa;
using ListaDeTarefa.Application.Interfaces.IService;
using ListaDeTarefa.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Controllers
{
	public class PessoaControllerTests
	{
		private readonly Mock<IPessoaService> _service = new();
		private readonly PessoaController _controller;

		public PessoaControllerTests()
		{
			_controller = new PessoaController(_service.Object);
		}

		[Fact]
		public async Task BuscarPorId_DeveRetornarBadRequest_QuandoIdVazio()
		{
			var resultado = await _controller.BuscarPorId(Guid.Empty);

			Assert.IsType<BadRequestObjectResult>(resultado.Result);
		}

		[Fact]
		public async Task BuscarPorId_DeveRetornarNotFound_QuandoNaoExiste()
		{
			var id = Guid.NewGuid();
			_service.Setup(s => s.BuscarPorId(id)).ReturnsAsync((PessoaDto?)null);

			var resultado = await _controller.BuscarPorId(id);

			Assert.IsType<NotFoundResult>(resultado.Result);
		}

		[Fact]
		public async Task BuscarPorId_DeveRetornarOk_QuandoExiste()
		{
			var id = Guid.NewGuid();
			var dto = new PessoaDto { Id = id, Nome = "Ana" };
			_service.Setup(s => s.BuscarPorId(id)).ReturnsAsync(dto);

			var resultado = await _controller.BuscarPorId(id);

			var ok = Assert.IsType<OkObjectResult>(resultado.Result);
			Assert.Same(dto, ok.Value);
		}

		[Fact]
		public async Task Adicionar_DeveRetornarBadRequest_QuandoDtoNulo()
		{
			var resultado = await _controller.Adicionar(null!);

			Assert.IsType<BadRequestObjectResult>(resultado.Result);
		}

		[Fact]
		public async Task Adicionar_DeveRetornarCreated_QuandoValido()
		{
			var create = new PessoaCreateDto { Nome = "Ana" };
			var criado = new PessoaDto { Id = Guid.NewGuid(), Nome = "Ana" };
			_service.Setup(s => s.Adicionar(create)).ReturnsAsync(criado);

			var resultado = await _controller.Adicionar(create);

			var created = Assert.IsType<CreatedAtActionResult>(resultado.Result);
			Assert.Equal(nameof(PessoaController.BuscarPorId), created.ActionName);
			Assert.Same(criado, created.Value);
		}

		[Fact]
		public async Task Adicionar_DeveRetornarBadRequest_QuandoServicoLancaArgumentException()
		{
			var create = new PessoaCreateDto();
			_service.Setup(s => s.Adicionar(create)).ThrowsAsync(new ArgumentException("inválido"));

			var resultado = await _controller.Adicionar(create);

			var bad = Assert.IsType<BadRequestObjectResult>(resultado.Result);
			Assert.Equal("inválido", bad.Value);
		}

		[Fact]
		public async Task BuscarTodos_DeveRetornarOk_ComLista()
		{
			var lista = new List<PessoaDto> { new() { Id = Guid.NewGuid(), Nome = "Ana" } };
			_service.Setup(s => s.BuscarTodos()).ReturnsAsync(lista);

			var resultado = await _controller.BuscarTodos();

			var ok = Assert.IsType<OkObjectResult>(resultado.Result);
			Assert.Same(lista, ok.Value);
		}

		[Fact]
		public async Task Atualizar_DeveRetornarBadRequest_QuandoIdVazio()
		{
			var resultado = await _controller.Atualizar(Guid.Empty, new PessoaUpdateDto());

			Assert.IsType<BadRequestObjectResult>(resultado);
		}

		[Fact]
		public async Task Atualizar_DeveRetornarNotFound_QuandoNaoExiste()
		{
			var id = Guid.NewGuid();
			var dto = new PessoaUpdateDto();
			_service.Setup(s => s.Atualizar(id, dto)).ThrowsAsync(new KeyNotFoundException());

			var resultado = await _controller.Atualizar(id, dto);

			Assert.IsType<NotFoundResult>(resultado);
		}

		[Fact]
		public async Task Atualizar_DeveRetornarBadRequest_QuandoServicoLancaArgumentException()
		{
			var id = Guid.NewGuid();
			var dto = new PessoaUpdateDto();
			_service.Setup(s => s.Atualizar(id, dto)).ThrowsAsync(new ArgumentException("inválido"));

			var resultado = await _controller.Atualizar(id, dto);

			var bad = Assert.IsType<BadRequestObjectResult>(resultado);
			Assert.Equal("inválido", bad.Value);
		}

		[Fact]
		public async Task Atualizar_DeveRetornarBadRequest_QuandoDtoNulo()
		{
			var resultado = await _controller.Atualizar(Guid.NewGuid(), null!);

			Assert.IsType<BadRequestObjectResult>(resultado);
			_service.Verify(s => s.Atualizar(It.IsAny<Guid>(), It.IsAny<PessoaUpdateDto>()), Times.Never);
		}

		[Fact]
		public async Task Atualizar_DeveRetornarNoContent_QuandoValido()
		{
			var id = Guid.NewGuid();
			var dto = new PessoaUpdateDto();

			var resultado = await _controller.Atualizar(id, dto);

			Assert.IsType<NoContentResult>(resultado);
			_service.Verify(s => s.Atualizar(id, dto), Times.Once);
		}

		[Fact]
		public async Task Remover_DeveRetornarBadRequest_QuandoIdVazio()
		{
			var resultado = await _controller.Remover(Guid.Empty);

			Assert.IsType<BadRequestObjectResult>(resultado);
		}

		[Fact]
		public async Task Remover_DeveRetornarNotFound_QuandoNaoExiste()
		{
			var id = Guid.NewGuid();
			_service.Setup(s => s.Remover(id)).ThrowsAsync(new KeyNotFoundException());

			var resultado = await _controller.Remover(id);

			Assert.IsType<NotFoundResult>(resultado);
		}

		[Fact]
		public async Task Remover_DeveRetornarNoContent_QuandoExiste()
		{
			var id = Guid.NewGuid();

			var resultado = await _controller.Remover(id);

			Assert.IsType<NoContentResult>(resultado);
			_service.Verify(s => s.Remover(id), Times.Once);
		}
	}
}