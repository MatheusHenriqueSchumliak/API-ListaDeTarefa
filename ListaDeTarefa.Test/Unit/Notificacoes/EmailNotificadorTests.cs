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
		public async Task EnviarAsync_DeveEnviarEmailERegistrarLog_QuandoServidorSmtpResponde()
		{
			using var servidor = new ServidorSmtpFalso();
			var notificador = CriarNotificador(new EmailOptions
			{
				Host = "127.0.0.1",
				Porta = servidor.Porta,
				UsarSsl = false,
				Remetente = "remetente@teste.com"
			});
			_logger.Setup(l => l.IsEnabled(LogLevel.Information)).Returns(true);

			await notificador.EnviarAsync(CriarPessoa(), "mensagem");
			var recebido = await servidor.AguardarMensagemAsync();

			Assert.Contains("RCPT TO:<ana@teste.com>", recebido);
			_logger.Verify(l => l.Log(
				LogLevel.Information,
				It.IsAny<EventId>(),
				It.IsAny<It.IsAnyType>(),
				It.IsAny<Exception?>(),
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
		}

		[Fact]
		public async Task EnviarAsync_NaoDeveRegistrarLog_QuandoInformationDesabilitado()
		{
			using var servidor = new ServidorSmtpFalso();
			var notificador = CriarNotificador(new EmailOptions
			{
				Host = "127.0.0.1",
				Porta = servidor.Porta,
				UsarSsl = false,
				Remetente = "remetente@teste.com"
			});
			_logger.Setup(l => l.IsEnabled(LogLevel.Information)).Returns(false);

			await notificador.EnviarAsync(CriarPessoa(), "mensagem");

			_logger.Verify(l => l.Log(
				LogLevel.Information,
				It.IsAny<EventId>(),
				It.IsAny<It.IsAnyType>(),
				It.IsAny<Exception?>(),
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Never);
		}

		private sealed class ServidorSmtpFalso : IDisposable
		{
			private readonly System.Net.Sockets.TcpListener _listener = new(System.Net.IPAddress.Loopback, 0);
			private readonly Task<string> _atendimento;

			public ServidorSmtpFalso()
			{
				_listener.Start();
				_atendimento = Atender();
			}

			public int Porta => ((System.Net.IPEndPoint)_listener.LocalEndpoint).Port;

			public Task<string> AguardarMensagemAsync() => _atendimento.WaitAsync(TimeSpan.FromSeconds(10));

			private async Task<string> Atender()
			{
				using var cliente = await _listener.AcceptTcpClientAsync();
				using var stream = cliente.GetStream();
				using var leitor = new StreamReader(stream);
				using var escritor = new StreamWriter(stream) { AutoFlush = true, NewLine = "\r\n" };
				var recebido = new System.Text.StringBuilder();

				await escritor.WriteLineAsync("220 pronto");
				var emDados = false;
				string? linha;
				while ((linha = await leitor.ReadLineAsync()) is not null)
				{
					recebido.AppendLine(linha);
					if (emDados)
					{
						if (linha == ".")
						{
							emDados = false;
							await escritor.WriteLineAsync("250 OK");
						}
						continue;
					}

					if (linha.StartsWith("DATA", StringComparison.OrdinalIgnoreCase))
					{
						emDados = true;
						await escritor.WriteLineAsync("354 envie");
					}
					else if (linha.StartsWith("QUIT", StringComparison.OrdinalIgnoreCase))
					{
						await escritor.WriteLineAsync("221 tchau");
						break;
					}
					else
					{
						await escritor.WriteLineAsync("250 OK");
					}
				}

				return recebido.ToString();
			}

			public void Dispose() => _listener.Stop();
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
