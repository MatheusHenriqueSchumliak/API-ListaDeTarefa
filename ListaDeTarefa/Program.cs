using ListaDeTarefa.Infrastructure.DependencyInjection;
using ListaDeTarefa.Application.DependencyInjection;
using ListaDeTarefa.DependencyInjection;
using System.Text.Json.Serialization;

namespace ListaDeTarefa
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.

			builder.Services.AddControllers();

			builder.Services.AddValidationServices();
			builder.Services.AddInfrastructureServices(builder.Configuration);

			builder.Services.AddProjectDependencies();

			builder.Services.AddControllers()
					.AddJsonOptions(options =>
					{
						options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
					});

			// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
			builder.Services.AddEndpointsApiExplorer();
			builder.Services.AddSwaggerGen();

			builder.Services.AddSwaggerDocumentation();

			var app = builder.Build();

			// Swagger habilitado também em produção
			app.UseSwaggerDocumentation();

			// No Azure, o HTTPS é terminado no proxy; só redireciona em desenvolvimento
			if (app.Environment.IsDevelopment())
			{
				app.UseHttpsRedirection();
			}

			app.UseHttpsRedirection();

			app.UseAuthorization();

			app.MapControllers();

			// Rota inicial
			app.MapGet("/", () => Results.Ok("API Lista de Tarefa está funcionando!"));

			app.Run();
		}
	}
}
