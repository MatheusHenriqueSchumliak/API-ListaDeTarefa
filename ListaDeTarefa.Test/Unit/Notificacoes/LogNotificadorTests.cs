using ListaDeTarefa.Domain.Entities;
using ListaDeTarefa.Domain.Enumerables;
using ListaDeTarefa.Infrastructure.Notificacoes;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Notificacoes
{
	public class LogNotificadorTests
	{
		[Fact]
		public async Task EnviarAsync_DeveRegistrarLogInformativo()
		{
			var logger = new Mock<ILogger<LogNotificador>>();
			var notificador = new LogNotificador(logger.Object);
			var pessoa = Pessoa.Criar("Ana", "Silva", "ana@teste.com", "11999999999", "11999999999", DateTimeOffset.UtcNow.AddYears(-30), TipoPessoa.Cliente);

			await notificador.EnviarAsync(pessoa, "mensagem");

			logger.Verify(l => l.Log(
				LogLevel.Information,
				It.IsAny<EventId>(),
				It.IsAny<It.IsAnyType>(),
				It.IsAny<Exception?>(),
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
		}
	}
}
