using ListaDeTarefa.Domain.Entities;
using ListaDeTarefa.Domain.Enumerables;
using ListaDeTarefa.Infrastructure.Notificacoes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Notificacoes
{
	public class EmailNotificadorTests
	{
		private readonly Mock<ILogger<EmailNotificador>> _logger = new();

		private static Pessoa CriarPessoa(string email = "ana@teste.com") =>
			Pessoa.Criar("Ana", "Silva", email, "11999999999", "11999999999", DateTimeOffset.UtcNow.AddYears(-30), TipoPessoa.Cliente);

		private EmailNotificador CriarNotificador(EmailOptions options) =>
			new(Options.Create(options), _logger.Object);

		[Theory]
		[InlineData("", "remetente@teste.com")]
		[InlineData("   ", "remetente@teste.com")]
		[InlineData("localhost", "")]
		[InlineData("localhost", "   ")]
		public async Task EnviarAsync_DeveLancarInvalidOperationException_QuandoConfiguracaoIncompleta(string host, string remetente)
		{
			var notificador = CriarNotificador(new EmailOptions { Host = host, Remetente = remetente });

			await Assert.ThrowsAsync<InvalidOperationException>(() => notificador.EnviarAsync(CriarPessoa(), "mensagem"));
		}

		[Fact]
		public async Task EnviarAsync_DeveLancarFormatException_QuandoEmailDaPessoaInvalido()
		{
			var notificador = CriarNotificador(new EmailOptions
			{
				Host = "localhost",
				Porta = 1,
				Remetente = "remetente@teste.com"
			});

			await Assert.ThrowsAsync<FormatException>(() => notificador.EnviarAsync(CriarPessoa("email-invalido"), "mensagem"));
		}

		[Fact]
		public async Task EnviarAsync_DeveLancarExcecao_QuandoServidorSmtpIndisponivel()
		{
			var notificador = CriarNotificador(new EmailOptions
			{
				Host = "localhost",
				Porta = 1,
				UsarSsl = false,
				Usuario = "usuario",
				Senha = "senha",
				Remetente = "remetente@teste.com"
			});

			await Assert.ThrowsAnyAsync<Exception>(() => notificador.EnviarAsync(CriarPessoa(), "mensagem"));

			_logger.Verify(l => l.Log(
				LogLevel.Information,
				It.IsAny<EventId>(),
				It.IsAny<It.IsAnyType>(),
				It.IsAny<Exception?>(),
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Never);
		}
	}
}
