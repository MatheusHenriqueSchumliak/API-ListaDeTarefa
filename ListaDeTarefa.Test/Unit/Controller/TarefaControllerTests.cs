using ListaDeTarefa.Application.DTOs.Tarefa;
using ListaDeTarefa.Application.DTOs.Pessoa;
using ListaDeTarefa.Application.Interfaces;
using ListaDeTarefa.Application.Interfaces.IService;
using ListaDeTarefa.Domain.Events;
using ListaDeTarefa.Test.Fixtures;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json.Nodes;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Controller
{
	public class TarefaControllerTests : IClassFixture<CustomWebApplicationFactory>
	{
		private readonly HttpClient _client;

		public TarefaControllerTests(CustomWebApplicationFactory factory)
		{
			_client = factory.CreateClient();
		}

		[Fact]
		public async Task GetTodos_DeveRetornar200()
		{
			// Act
			var response = await _client.GetAsync("/api/Tarefa/BuscarTodos");

			// Assert
			Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		}

		[Fact]
		public async Task Post_Adicionar_DeveRetornar201()
		{
			// Arrange
			var descricaoUnica = $"Tarefa Teste {Guid.NewGuid()}";
			var dto = new TarefaCreateDto { Descricao = descricaoUnica };

			// Act
			var response = await _client.PostAsJsonAsync("/api/Tarefa/Adicionar", dto);

			// Assert
			Assert.Equal(HttpStatusCode.Created, response.StatusCode);
		}

		[Fact]
		public async Task Post_Adicionar_DeveRetornar400_DescricaoVazia()
		{
			// Arrange
			var dto = new TarefaCreateDto { Descricao = "" };

			// Act
			var response = await _client.PostAsJsonAsync("/api/Tarefa/Adicionar", dto);

			// Assert
			Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		}

		[Fact]
		public async Task Get_BuscarPorId_DeveRetornar404_ParaIdInexistente()
		{
			// Arrange
			var id = Guid.NewGuid();

			// Act
			var response = await _client.GetAsync($"/api/Tarefa/BuscarPorId/{id}");

			// Assert
			Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
		}

		[Fact]
		public async Task Get_BuscarPorDescricao_DeveRetornar404_ParaDescricaoInexistente()
		{
			// Act
			var response = await _client.GetAsync($"/api/Tarefa/BuscarPorDescricao/descricao-inexistente-{Guid.NewGuid()}");

			// Assert
			Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
		}

		[Fact]
		public async Task Put_Atualizar_DeveRetornar400_ParaIdVazio()
		{
			// Arrange
			var dto = new TarefaUpdateDto { Descricao = "Atualizada" };

			// Act
			var response = await _client.PutAsJsonAsync($"/api/Tarefa/Atualizar/{Guid.Empty}", dto);

			// Assert
			Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		}

		[Fact]
		public async Task Delete_Remover_DeveRetornar400_ParaIdVazio()
		{
			// Act
			var response = await _client.DeleteAsync($"/api/Tarefa/Remover/{Guid.Empty}");

			// Assert
			Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		}

		[Fact]
		public async Task Fluxo_DeveEditarAtribuirEConcluirSeparadamente()
		{
			var despachante = new Mock<IDespachanteEventos>();
			despachante.Setup(d => d.DespacharAsync(It.IsAny<IEnumerable<IEventoDominio>>(), It.IsAny<CancellationToken>()))
				.Returns(Task.CompletedTask);
			using var factory = new CustomWebApplicationFactory().WithWebHostBuilder(builder =>
				builder.ConfigureServices(services =>
				{
					services.RemoveAll<IDespachanteEventos>();
					services.AddScoped(_ => despachante.Object);
				}));
			using var client = factory.CreateClient();
			var pessoaResponse = await client.PostAsJsonAsync("/api/Pessoa/Adicionar", new PessoaCreateDto
			{
				Nome = "Ana", Sobrenome = "Silva", Email = "ana@example.com", Telefone = "123",
				WhatsApp = "123", DataNascimento = DateTimeOffset.UtcNow.AddYears(-30)
			});
			Assert.Equal(HttpStatusCode.Created, pessoaResponse.StatusCode);
			var pessoa = await pessoaResponse.Content.ReadFromJsonAsync<PessoaDto>();
			var createResponse = await client.PostAsJsonAsync("/api/Tarefa/Adicionar",
				new TarefaCreateDto { Descricao = $"Original {Guid.NewGuid()}" });
			Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
			var tarefa = (await createResponse.Content.ReadFromJsonAsync<TarefaDto>())!;
			Assert.Null(tarefa.PessoaId);

			var descricao = $"Alterada {Guid.NewGuid()}";
			var update = await client.PutAsJsonAsync($"/tarefas/{tarefa.Id}", new TarefaUpdateDto { Descricao = descricao });
			Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
			var aposEdicao = await client.GetFromJsonAsync<TarefaDto>($"/api/Tarefa/BuscarPorId/{tarefa.Id}");
			Assert.Equal(descricao, aposEdicao!.Descricao);
			Assert.Equal('P', aposEdicao.Status);
			Assert.Null(aposEdicao.DataConclusao);

			var atribuir = await client.PutAsync($"/tarefas/{tarefa.Id}/pessoa/{pessoa!.Id}", null);
			Assert.Equal(HttpStatusCode.NoContent, atribuir.StatusCode);
			var atribuida = await client.GetFromJsonAsync<TarefaDto>($"/api/Tarefa/BuscarPorId/{tarefa.Id}");
			Assert.Equal(pessoa.Id, atribuida!.PessoaId);
			despachante.Verify(d => d.DespacharAsync(It.Is<IEnumerable<IEventoDominio>>(eventos =>
				eventos.OfType<TarefaAtribuidaEvento>().Any(e => e.TarefaId == tarefa.Id && e.PessoaId == pessoa.Id)),
				It.IsAny<CancellationToken>()), Times.Once);

			Assert.Equal(HttpStatusCode.NoContent, (await client.PatchAsync($"/tarefas/{tarefa.Id}/concluir", null)).StatusCode);
			var concluida = await client.GetFromJsonAsync<TarefaDto>($"/api/Tarefa/BuscarPorId/{tarefa.Id}");
			Assert.Equal('C', concluida!.Status);
			Assert.NotNull(concluida.DataConclusao);
			despachante.Verify(d => d.DespacharAsync(It.Is<IEnumerable<IEventoDominio>>(eventos =>
				eventos.OfType<TarefaConcluidaEvento>().Any(e => e.TarefaId == tarefa.Id)),
				It.IsAny<CancellationToken>()), Times.Once);
			Assert.Equal(HttpStatusCode.Conflict, (await client.PatchAsync($"/tarefas/{tarefa.Id}/concluir", null)).StatusCode);
			Assert.Equal(HttpStatusCode.Conflict, (await client.PutAsJsonAsync($"/tarefas/{tarefa.Id}", new { descricao = "Não permitida" })).StatusCode);
		}

		[Fact]
		public async Task ErrosConhecidos_DevolvemProblemDetails()
		{
			var inexistente = Guid.NewGuid();
			var descricao = $"Duplicada {Guid.NewGuid()}";
			Assert.Equal(HttpStatusCode.Created, (await _client.PostAsJsonAsync("/api/Tarefa/Adicionar", new { descricao })).StatusCode);

			var respostas = new[]
			{
				(await _client.DeleteAsync($"/api/Tarefa/Remover/{inexistente}"), HttpStatusCode.NotFound),
				(await _client.PutAsJsonAsync($"/tarefas/{inexistente}", new { descricao = "Nova" }), HttpStatusCode.NotFound),
				(await _client.PatchAsync($"/tarefas/{inexistente}/concluir", null), HttpStatusCode.NotFound),
				(await _client.PostAsJsonAsync("/api/Tarefa/Adicionar", new { descricao }), HttpStatusCode.Conflict),
				(await _client.PostAsJsonAsync("/api/Pessoa/Adicionar", new PessoaCreateDto()), HttpStatusCode.BadRequest),
				(await _client.DeleteAsync($"/api/Pessoa/Remover/{inexistente}"), HttpStatusCode.NotFound)
			};

			foreach (var (response, status) in respostas)
			{
				Assert.Equal(status, response.StatusCode);
				Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
				var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
				Assert.Equal((int)status, problem!.Status);
				Assert.False(string.IsNullOrWhiteSpace(problem.Detail));
			}
		}

		[Fact]
		public async Task ErroConhecido_ComAcceptNaoSuportado_DevolveProblemDetails()
		{
			using var request = new HttpRequestMessage(HttpMethod.Delete, $"/api/Tarefa/Remover/{Guid.NewGuid()}");
			request.Headers.Accept.ParseAdd("text/plain");
			var response = await _client.SendAsync(request);
			Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
			Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
			Assert.Equal(404, (await response.Content.ReadFromJsonAsync<ProblemDetails>())!.Status);
		}

		[Fact]
		public async Task ErroInesperado_Devolve500SemExporDetalhes()
		{
			var service = new Mock<ITarefaService>();
			service.Setup(s => s.BuscarTodos()).ThrowsAsync(new Exception("detalhe interno"));
			using var factory = new CustomWebApplicationFactory().WithWebHostBuilder(builder =>
			{
				builder.UseEnvironment("Production");
				builder.ConfigureServices(services =>
				{
					services.RemoveAll<ITarefaService>();
					services.AddScoped(_ => service.Object);
				});
			});
			using var client = factory.CreateClient();
			var response = await client.GetAsync("/api/Tarefa/BuscarTodos");
			Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
			Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
			Assert.DoesNotContain("detalhe interno", await response.Content.ReadAsStringAsync());
		}

		[Fact]
		public async Task Atualizar_RejeitaStatusNoCorpo()
		{
			var response = await _client.PutAsJsonAsync($"/tarefas/{Guid.NewGuid()}", new { descricao = "Teste", status = "C" });
			Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		}

		[Fact]
		public async Task Atribuir_DeveRetornar404ParaPessoaOuTarefaInexistente()
		{
			var create = await _client.PostAsJsonAsync("/api/Tarefa/Adicionar", new { descricao = $"Tarefa {Guid.NewGuid()}" });
			var tarefa = await create.Content.ReadFromJsonAsync<TarefaDto>();
			Assert.Equal(HttpStatusCode.NotFound, (await _client.PutAsync($"/tarefas/{tarefa!.Id}/pessoa/{Guid.NewGuid()}", null)).StatusCode);
			Assert.Equal(HttpStatusCode.NotFound, (await _client.PutAsync($"/tarefas/{Guid.NewGuid()}/pessoa/{Guid.NewGuid()}", null)).StatusCode);
			Assert.Equal(HttpStatusCode.BadRequest, (await _client.PutAsync($"/tarefas/{Guid.Empty}/pessoa/{Guid.NewGuid()}", null)).StatusCode);
		}

		[Fact]
		public async Task Health_DeveResponder()
		{
			var response = await _client.GetAsync("/health");
			Assert.Equal(HttpStatusCode.OK, response.StatusCode);
			Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
		}

		[Fact]
		public async Task Swagger_DeveDocumentarNovasRotas()
		{
			var response = await _client.GetAsync("/swagger/v1/swagger.json");
			Assert.Equal(HttpStatusCode.OK, response.StatusCode);
			var json = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
			Assert.NotNull(json["paths"]!["/tarefas/{id}"]!["put"]);
			Assert.NotNull(json["paths"]!["/tarefas/{id}/concluir"]!["patch"]);
			Assert.NotNull(json["paths"]!["/tarefas/{id}/pessoa/{pessoaId}"]!["put"]);
		}
	}
}