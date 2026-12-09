using ListaDeTarefa.Infrastructure.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Events
{
	public class ProcessadorEventosServiceCancelamentoTests
	{
		[Fact]
		public async Task Processador_DeveFinalizarSemErro_QuandoCancelado()
		{
			var fila = new FilaEventos();
			var services = new ServiceCollection();
			services.AddSingleton(fila);
			using var provider = services.BuildServiceProvider();
			var processador = new ProcessadorEventosService(fila, provider.GetRequiredService<IServiceScopeFactory>(), NullLogger<ProcessadorEventosService>.Instance);

			await processador.StartAsync(CancellationToken.None);
			await processador.StopAsync(CancellationToken.None);

			Assert.True(processador.ExecuteTask!.IsCompleted);
			Assert.False(processador.ExecuteTask.IsFaulted);
		}

		[Fact]
		public async Task Processador_DeveFinalizarSemErro_QuandoFilaEncerrada()
		{
			var fila = new FilaEventos();
			using var provider = new ServiceCollection().BuildServiceProvider();
			var processador = new ProcessadorEventosService(fila, provider.GetRequiredService<IServiceScopeFactory>(), NullLogger<ProcessadorEventosService>.Instance);

			await processador.StartAsync(CancellationToken.None);
			Assert.True(fila.Completar());
			await processador.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(5));

			Assert.True(processador.ExecuteTask.IsCompletedSuccessfully);
			Assert.False(fila.Completar());
			await processador.StopAsync(CancellationToken.None);
		}
	}
}
