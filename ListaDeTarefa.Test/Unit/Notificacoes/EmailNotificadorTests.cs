using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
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
		private readonly Mock<ISmtpEnviador> _enviador = new();

		private static Pessoa CriarPessoa(string email = "ana@teste.com") =>
			Pessoa.Criar("Ana", "Silva", email, "11999999999", "11999999999", DateTimeOffset.UtcNow.AddYears(-30), TipoPessoa.Cliente);

		private EmailNotificador CriarNotificador(EmailOptions options) =>
			new(Options.Create(options), _enviador.Object, _logger.Object);

		private void VerificarLog(Times vezes) =>
			_logger.Verify(l => l.Log(
				LogLevel.Information,
				It.IsAny<EventId>(),
				It.IsAny<It.IsAnyType>(),
				It.IsAny<Exception?>(),
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()), vezes);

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
		public async Task EnviarAsync_DeveEnviarEmailERegistrarLog_QuandoInformationHabilitado()
		{
			var notificador = CriarNotificador(new EmailOptions { Host = "localhost", Remetente = "remetente@teste.com" });
			_logger.Setup(l => l.IsEnabled(LogLevel.Information)).Returns(true);

			await notificador.EnviarAsync(CriarPessoa(), "mensagem");

			_enviador.Verify(e => e.EnviarAsync(It.Is<MailMessage>(m => m.To[0].Address == "ana@teste.com"), It.IsAny<CancellationToken>()), Times.Once);
			VerificarLog(Times.Once());
		}

		[Fact]
		public async Task EnviarAsync_NaoDeveRegistrarLog_QuandoInformationDesabilitado()
		{
			var notificador = CriarNotificador(new EmailOptions { Host = "localhost", Remetente = "remetente@teste.com" });
			_logger.Setup(l => l.IsEnabled(LogLevel.Information)).Returns(false);

			await notificador.EnviarAsync(CriarPessoa(), "mensagem");

			VerificarLog(Times.Never());
		}

		[Fact]
		public async Task EnviarAsync_DeveLancarFormatException_QuandoEmailDaPessoaInvalido()
		{
			var notificador = CriarNotificador(new EmailOptions { Host = "localhost", Remetente = "remetente@teste.com" });

			await Assert.ThrowsAsync<FormatException>(() => notificador.EnviarAsync(CriarPessoa("email-invalido"), "mensagem"));
		}

		[Fact]
		public async Task EnviarAsync_DevePropagarExcecaoENaoRegistrarLog_QuandoEnvioFalha()
		{
			_enviador.Setup(e => e.EnviarAsync(It.IsAny<MailMessage>(), It.IsAny<CancellationToken>()))
				.ThrowsAsync(new SmtpException("falha"));
			var notificador = CriarNotificador(new EmailOptions { Host = "localhost", Remetente = "remetente@teste.com" });

			await Assert.ThrowsAsync<SmtpException>(() => notificador.EnviarAsync(CriarPessoa(), "mensagem"));

			VerificarLog(Times.Never());
		}

		[Fact]
		public async Task SmtpEnviador_DeveLancarExcecao_QuandoServidorIndisponivel()
		{
			var enviador = new SmtpEnviador(Options.Create(new EmailOptions { Host = "localhost", Porta = 1, Usuario = "usuario", Senha = "senha" }));
			using var email = new MailMessage("remetente@teste.com", "ana@teste.com", "assunto", "mensagem");

			await Assert.ThrowsAnyAsync<Exception>(() => enviador.EnviarAsync(email));
		}

		[Fact]
		public async Task SmtpEnviador_DeveEntregarMensagemAoServidor_QuandoDisponivel()
		{
			using var servidor = new ServidorSmtpFalso();
			var enviador = new SmtpEnviador(Options.Create(new EmailOptions { Host = "127.0.0.1", Porta = servidor.Porta, UsarSsl = false }));
			using var email = new MailMessage("remetente@teste.com", "ana@teste.com", "assunto", "mensagem");

			await enviador.EnviarAsync(email);
			var comandos = await servidor.Comandos.WaitAsync(TimeSpan.FromSeconds(10));

			Assert.Contains(comandos, c => c.Contains("ana@teste.com", StringComparison.Ordinal));
		}

		private sealed class ServidorSmtpFalso : IDisposable
		{
			private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
			private readonly TaskCompletionSource<List<string>> _comandos = new(TaskCreationOptions.RunContinuationsAsynchronously);

			public int Porta => ((IPEndPoint)_listener.LocalEndpoint).Port;
			public Task<List<string>> Comandos => _comandos.Task;

			public ServidorSmtpFalso()
			{
				_listener.Start();
				_ = AtenderAsync();
			}

			private async Task AtenderAsync()
			{
				var recebidos = new List<string>();
				try
				{
					using var cliente = await _listener.AcceptTcpClientAsync();
					using var stream = cliente.GetStream();
					using var leitor = new StreamReader(stream);
					await using var escritor = new StreamWriter(stream) { NewLine = "\r\n", AutoFlush = true };

					await escritor.WriteLineAsync("220 localhost pronto");
					var emDados = false;
					while (await leitor.ReadLineAsync() is { } linha)
					{
						if (emDados)
						{
							if (linha == ".")
							{
								emDados = false;
								await escritor.WriteLineAsync("250 ok");
							}
							continue;
						}

						recebidos.Add(linha);
						await escritor.WriteLineAsync(ResponderComando(linha, out emDados));
						if (linha.StartsWith("QUIT", StringComparison.OrdinalIgnoreCase))
							break;
					}
				}
				catch (Exception ex) when (ex is IOException or ObjectDisposedException or SocketException)
				{
					// Conexão encerrada pelo cliente ou pelo teste.
				}
				finally
				{
					_comandos.TrySetResult(recebidos);
				}
			}

			private static string ResponderComando(string linha, out bool iniciaDados)
			{
				iniciaDados = linha.StartsWith("DATA", StringComparison.OrdinalIgnoreCase);
				if (iniciaDados)
					return "354 envie";
				if (linha.StartsWith("EHLO", StringComparison.OrdinalIgnoreCase))
					return "250 localhost";
				return linha.StartsWith("QUIT", StringComparison.OrdinalIgnoreCase) ? "221 tchau" : "250 ok";
			}

			public void Dispose() => _listener.Stop();
		}
	}
}
