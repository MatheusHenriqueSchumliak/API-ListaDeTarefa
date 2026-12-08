using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Internal;
using ListaDeTarefa.Infrastructure.Context;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;

namespace ListaDeTarefa.Test.Fixtures
{
	public class CustomWebApplicationFactory : WebApplicationFactory<Program>
	{
		protected override void ConfigureWebHost(IWebHostBuilder builder)
		{
			builder.ConfigureServices(services =>
			{
                // Remove o DbContextPool e serviços relacionados
                services.RemoveAll(typeof(IDbContextOptionsConfiguration<ListaDeTarefaContexto>));
				services.RemoveAll(typeof(ListaDeTarefaContexto));
				services.RemoveAll(typeof(DbContextOptions<ListaDeTarefaContexto>));
				services.RemoveAll(typeof(IDbContextPool<ListaDeTarefaContexto>));
				services.RemoveAll(typeof(IScopedDbContextLease<ListaDeTarefaContexto>));

				// Adiciona um banco de dados InMemory para testes
				services.AddDbContext<ListaDeTarefaContexto>(options =>
				{
					options.UseInMemoryDatabase("TestDatabase");
				});
					});
				}

				protected override IHost CreateHost(IHostBuilder builder)
				{
					var host = base.CreateHost(builder);
					using var scope = host.Services.CreateScope();
					scope.ServiceProvider.GetRequiredService<ListaDeTarefaContexto>()
						.Database.EnsureCreated();
					return host;
				}
	}
}