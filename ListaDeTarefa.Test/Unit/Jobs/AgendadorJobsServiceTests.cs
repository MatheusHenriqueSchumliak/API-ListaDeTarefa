using ListaDeTarefa.Application.DTOs.RelatorioSemanal;
using ListaDeTarefa.Application.Interfaces;
using ListaDeTarefa.Application.Interfaces.IService;
using ListaDeTarefa.Infrastructure.Jobs;
using ListaDeTarefa.Infrastructure.Jobs.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Moq;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Jobs
{
	public class AgendadorJobsServiceTests
	{
		private static readonly DateTimeOffset _inicio = new(2025, 6, 2, 12, 0, 30, TimeSpan.Zero);

		private static Mock<IJob> CriarJob(string nome, Func<Task>? acao = null)
		{
			var job = new Mock<IJob>();
			job.SetupGet(j => j.Nome).Returns(nome);
			job.Setup(j => j.ExecutarAsync(It.IsAny<CancellationToken>())).Returns(acao ?? (() => Task.CompletedTask));
			return job;
		}

		private static IServiceScopeFactory CriarScopeFactory(params IJob[][] chamadas)
		{
			var contador = 0;
			var services = new ServiceCollection();
			services.AddScoped<IEnumerable<IJob>>(_ =>
			{
				if (chamadas.Length == 0)
					return [];

				var indice = Math.Min(contador++, chamadas.Length - 1);
				return chamadas[indice];
			});
			return services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>();
		}

		private static AgendadorJobsService CriarServico(IServiceScopeFactory factory, FakeTimeProvider tempo, Dictionary<string, JobAgendamentoOptions> agendamentos)
		{
			var opcoes = Options.Create(new JobsOptions { FusoHorario = "UTC", Agendamentos = agendamentos });
			return new AgendadorJobsService(factory, opcoes, tempo, NullLogger<AgendadorJobsService>.Instance);
		}

		private static async Task AvancarAte(FakeTimeProvider tempo, Task condicao)
		{
			for (var i = 0; i < 500 && !condicao.IsCompleted; i++)
			{
				tempo.Advance(TimeSpan.FromMinutes(1));
				await Task.Delay(10);
			}

			await condicao.WaitAsync(TimeSpan.FromSeconds(5));
		}

		[Fact]
		public async Task ExecuteAsync_DeveEncerrar_QuandoNaoHaJobsAgendados()
		{
			var tempo = new FakeTimeProvider(_inicio);
			var servico = CriarServico(CriarScopeFactory(), tempo, []);

			await servico.StartAsync(CancellationToken.None);
			await servico.ExecuteTask!;
			await servico.StopAsync(CancellationToken.None);

			Assert.True(servico.ExecuteTask!.IsCompletedSuccessfully);
		}

		[Fact]
		public async Task ExecuteAsync_DeveIgnorarJobsInativosEComCronInvalido()
		{
			var tempo = new FakeTimeProvider(_inicio);
			var inativo = CriarJob("Inativo");
			var invalido = CriarJob("Invalido");
			var semConfig = CriarJob("SemConfig");
			var agendamentos = new Dictionary<string, JobAgendamentoOptions>
			{
				["Inativo"] = new() { Cron = "* * * * *", Ativo = false },
				["Invalido"] = new() { Cron = "cron invalido", Ativo = true }
			};
			var servico = CriarServico(CriarScopeFactory([inativo.Object, invalido.Object, semConfig.Object]), tempo, agendamentos);

			await servico.StartAsync(CancellationToken.None);
			await servico.ExecuteTask!;

			inativo.Verify(j => j.ExecutarAsync(It.IsAny<CancellationToken>()), Times.Never);
			invalido.Verify(j => j.ExecutarAsync(It.IsAny<CancellationToken>()), Times.Never);
			semConfig.Verify(j => j.ExecutarAsync(It.IsAny<CancellationToken>()), Times.Never);
		}

		[Fact]
		public async Task ExecuteAsync_DeveEncerrar_QuandoCronNaoTemProximaOcorrencia()
		{
			var tempo = new FakeTimeProvider(_inicio);
			var job = CriarJob("Impossivel");
			var agendamentos = new Dictionary<string, JobAgendamentoOptions>
			{
				["Impossivel"] = new() { Cron = "0 0 30 2 *", Ativo = true }
			};
			var servico = CriarServico(CriarScopeFactory([job.Object]), tempo, agendamentos);

			await servico.StartAsync(CancellationToken.None);
			await servico.ExecuteTask!;

			job.Verify(j => j.ExecutarAsync(It.IsAny<CancellationToken>()), Times.Never);
		}

		[Fact]
		public async Task ExecuteAsync_DeveExecutarJobNoHorario_EFinalizarAoCancelar()
		{
			var tempo = new FakeTimeProvider(_inicio);
			var executou = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			var job = CriarJob("Minuto", () => { executou.TrySetResult(); return Task.CompletedTask; });
			var agendamentos = new Dictionary<string, JobAgendamentoOptions>
			{
				["Minuto"] = new() { Cron = "* * * * *", Ativo = true }
			};
			var servico = CriarServico(CriarScopeFactory([job.Object]), tempo, agendamentos);

			await servico.StartAsync(CancellationToken.None);
			await AvancarAte(tempo, executou.Task);
			await servico.StopAsync(CancellationToken.None);

			job.Verify(j => j.ExecutarAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
			Assert.True(servico.ExecuteTask!.IsCompletedSuccessfully);
		}

		[Fact]
		public async Task ExecuteAsync_DeveContinuar_QuandoJobLancaExcecao()
		{
			var tempo = new FakeTimeProvider(_inicio);
			var chamadas = 0;
			var segunda = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			var job = CriarJob("Falha", () =>
			{
				if (Interlocked.Increment(ref chamadas) >= 2)
					segunda.TrySetResult();
				throw new InvalidOperationException("falha");
			});
			var agendamentos = new Dictionary<string, JobAgendamentoOptions>
			{
				["Falha"] = new() { Cron = "* * * * *", Ativo = true }
			};
			var servico = CriarServico(CriarScopeFactory([job.Object]), tempo, agendamentos);

			await servico.StartAsync(CancellationToken.None);
			await AvancarAte(tempo, segunda.Task);
			await servico.StopAsync(CancellationToken.None);

			Assert.True(chamadas >= 2);
		}

		[Fact]
		public async Task ExecuteAsync_DeveRegistrarErro_QuandoJobNaoEncontradoNaExecucao()
		{
			var tempo = new FakeTimeProvider(_inicio);
			var job = CriarJob("Sumiu");
			var agendamentos = new Dictionary<string, JobAgendamentoOptions>
			{
				["Sumiu"] = new() { Cron = "* * * * *", Ativo = true }
			};
			var logger = new Mock<ILogger<AgendadorJobsService>>();
			logger.Setup(l => l.IsEnabled(It.IsAny<LogLevel>())).Returns(true);
			var erro = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			logger.Setup(l => l.Log(
				LogLevel.Error,
				It.IsAny<EventId>(),
				It.IsAny<It.IsAnyType>(),
				It.IsAny<Exception?>(),
				(Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()))
				.Callback(() => erro.TrySetResult());
			var opcoes = Options.Create(new JobsOptions { FusoHorario = "UTC", Agendamentos = agendamentos });
			var servico = new AgendadorJobsService(CriarScopeFactory([job.Object], []), opcoes, tempo, logger.Object);

			await servico.StartAsync(CancellationToken.None);
			await AvancarAte(tempo, erro.Task);
			await servico.StopAsync(CancellationToken.None);

			job.Verify(j => j.ExecutarAsync(It.IsAny<CancellationToken>()), Times.Never);
		}
		[Fact]
		public async Task ExecuteAsync_DeveExecutarImediatamente_QuandoProximaOcorrenciaJaVenceu()
		{
			var tempo = new FakeTimeProvider(_inicio);
			var executou = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
			var job = CriarJob("Atrasado", () => { executou.TrySetResult(); return Task.CompletedTask; });
			var agendamentos = new Dictionary<string, JobAgendamentoOptions>
			{
				["Atrasado"] = new() { Cron = "* * * * *", Ativo = true }
			};
			var avancou = 0;
			var logger = new Mock<ILogger<AgendadorJobsService>>();
			logger.Setup(l => l.IsEnabled(It.IsAny<LogLevel>())).Returns(true);
			logger.Setup(l => l.Log(
				LogLevel.Information,
				It.IsAny<EventId>(),
				It.IsAny<It.IsAnyType>(),
				It.IsAny<Exception?>(),
				(Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()))
				.Callback(() =>
				{
					if (Interlocked.Exchange(ref avancou, 1) == 0)
						tempo.Advance(TimeSpan.FromMinutes(5));
				});
			var opcoes = Options.Create(new JobsOptions { FusoHorario = "UTC", Agendamentos = agendamentos });
			var servico = new AgendadorJobsService(CriarScopeFactory([job.Object]), opcoes, tempo, logger.Object);

			await servico.StartAsync(CancellationToken.None);
			await executou.Task.WaitAsync(TimeSpan.FromSeconds(5));
			await servico.StopAsync(CancellationToken.None);

			job.Verify(j => j.ExecutarAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
		}
	}

	public class JobsSimplesTests
	{
		[Fact]
		public async Task ExemploLogJob_DeveExporNomeEExecutar()
		{
			var job = new ExemploLogJob(NullLogger<ExemploLogJob>.Instance);

			await job.ExecutarAsync(CancellationToken.None);

			Assert.Equal("ExemploLogJob", job.Nome);
		}

		[Fact]
		public async Task ExemploLogJob_DeveRegistrarLog_QuandoInformationHabilitado()
		{
			var logger = new Mock<ILogger<ExemploLogJob>>();
			logger.Setup(l => l.IsEnabled(LogLevel.Information)).Returns(true);
			var job = new ExemploLogJob(logger.Object);

			await job.ExecutarAsync(CancellationToken.None);

			logger.Verify(l => l.Log(
				LogLevel.Information,
				It.IsAny<EventId>(),
				It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("job de exemplo")),
				It.IsAny<Exception?>(),
				(Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()), Times.Once);
		}

		[Fact]
		public async Task GerarRelatorioSemanalJob_DeveGerarRelatorioComHoraAtual()
		{
			var agora = new DateTimeOffset(2025, 6, 9, 3, 0, 0, TimeSpan.Zero);
			var tempo = new FakeTimeProvider(agora);
			var servico = new Mock<IRelatorioSemanalService>();
			servico.Setup(s => s.GerarRelatorioSemanal(agora)).ReturnsAsync(new RelatorioSemanalDto());
			var job = new GerarRelatorioSemanalJob(servico.Object, tempo, NullLogger<GerarRelatorioSemanalJob>.Instance);

			await job.ExecutarAsync(CancellationToken.None);

			Assert.Equal("GerarRelatorioSemanalJob", job.Nome);
			servico.Verify(s => s.GerarRelatorioSemanal(agora), Times.Once);
		}

		[Fact]
		public async Task GerarRelatorioSemanalJob_DeveRegistrarLog_QuandoInformationHabilitado()
		{
			var agora = new DateTimeOffset(2025, 6, 9, 3, 0, 0, TimeSpan.Zero);
			var tempo = new FakeTimeProvider(agora);
			var servico = new Mock<IRelatorioSemanalService>();
			servico.Setup(s => s.GerarRelatorioSemanal(agora)).ReturnsAsync(new RelatorioSemanalDto());
			var logger = new Mock<Microsoft.Extensions.Logging.ILogger<GerarRelatorioSemanalJob>>();
			logger.Setup(l => l.IsEnabled(It.IsAny<Microsoft.Extensions.Logging.LogLevel>())).Returns(true);
			var job = new GerarRelatorioSemanalJob(servico.Object, tempo, logger.Object);

			await job.ExecutarAsync(CancellationToken.None);

			logger.Verify(l => l.Log(
				Microsoft.Extensions.Logging.LogLevel.Information,
				It.IsAny<Microsoft.Extensions.Logging.EventId>(),
				It.IsAny<It.IsAnyType>(),
				null,
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.AtLeastOnce);
		}

		[Fact]
		public void TimeProviderComFuso_DeveExporFusoInformado()
		{
			var fuso = TimeZoneInfo.Utc;

			var provider = new TimeProviderComFuso(fuso);

			Assert.Same(fuso, provider.LocalTimeZone);
		}

		[Fact]
		public void JobsOptions_DeveTerValoresPadrao()
		{
			var opcoes = new JobsOptions();
			var agendamento = new JobAgendamentoOptions();

			Assert.Equal("Jobs", JobsOptions.Secao);
			Assert.Equal("America/Sao_Paulo", opcoes.FusoHorario);
			Assert.Empty(opcoes.Agendamentos);
			Assert.Equal(string.Empty, agendamento.Cron);
			Assert.True(agendamento.Ativo);
		}
	}
}
