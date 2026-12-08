using ListaDeTarefa.Application.Interfaces;
using ListaDeTarefa.Infrastructure.DependencyInjection;
using ListaDeTarefa.Infrastructure.Notificacoes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ListaDeTarefa.Test.Unit.DependencyInjection
{
	public class ServiceCollectionExtensionsTests
	{
		private static ServiceProvider CriarProvider(bool emailAtivo)
		{
			var configuracao = new ConfigurationBuilder()
				.AddInMemoryCollection(new Dictionary<string, string?>
				{
					["ConnectionStrings:ListaDeTarefaConnection"] = "Host=localhost;Database=teste;Username=u;Password=p",
					["Jobs:FusoHorario"] = "UTC",
					["Email:Ativo"] = emailAtivo.ToString()
				})
				.Build();

			var services = new ServiceCollection();
			services.AddLogging();
			services.AddInfrastructureServices(configuracao);
			services.AddProjectDependencies();
			return services.BuildServiceProvider();
		}

		[Fact]
		public void AddInfrastructureServices_DeveRegistrarTimeProviderComFuso()
		{
			using var provider = CriarProvider(false);

			var tempo = provider.GetRequiredService<TimeProvider>();

			Assert.Equal(TimeZoneInfo.Utc.Id, tempo.LocalTimeZone.Id);
		}

		[Fact]
		public void AddInfrastructureServices_DeveRegistrarDbContextComNpgsql()
		{
			using var provider = CriarProvider(false);
			using var scope = provider.CreateScope();

			var contexto = scope.ServiceProvider.GetRequiredService<ListaDeTarefa.Infrastructure.Context.ListaDeTarefaContexto>();

			Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", contexto.Database.ProviderName);
		}

		[Fact]
		public void AddProjectDependencies_DeveUsarLogNotificador_QuandoEmailInativo()
		{
			using var provider = CriarProvider(false);
			using var scope = provider.CreateScope();

			Assert.IsType<LogNotificador>(scope.ServiceProvider.GetRequiredService<INotificador>());
		}

		[Fact]
		public void AddProjectDependencies_DeveUsarEmailNotificador_QuandoEmailAtivo()
		{
			using var provider = CriarProvider(true);
			using var scope = provider.CreateScope();

			Assert.IsType<EmailNotificador>(scope.ServiceProvider.GetRequiredService<INotificador>());
		}
	}
}
