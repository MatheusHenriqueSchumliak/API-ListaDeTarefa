using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace ListaDeTarefa.Test.Fixtures
{
	/// <summary>
	/// Servidor SMTP mínimo (com STARTTLS e certificado autoassinado) que atende uma única conexão.
	/// </summary>
	public sealed class ServidorSmtpFalso : IDisposable
	{
		private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
		private readonly TaskCompletionSource<List<string>> _comandos = new(TaskCreationOptions.RunContinuationsAsynchronously);
		private readonly X509Certificate2 _certificado = CriarCertificado();
		private readonly RemoteCertificateValidationCallback? _validacaoAnterior = ServicePointManager.ServerCertificateValidationCallback;

		public int Porta => ((IPEndPoint)_listener.LocalEndpoint).Port;
		public Task<List<string>> Comandos => _comandos.Task;

		public ServidorSmtpFalso()
		{
			ServicePointManager.ServerCertificateValidationCallback = (_, certificado, _, _) =>
				certificado?.GetCertHashString() == _certificado.GetCertHashString();
			_listener.Start();
			_ = AtenderAsync();
		}

		private static X509Certificate2 CriarCertificado()
		{
			using var chave = RSA.Create(2048);
			var requisicao = new CertificateRequest("CN=localhost", chave, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
			using var autoassinado = requisicao.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));
			return X509CertificateLoader.LoadPkcs12(autoassinado.Export(X509ContentType.Pfx), null);
		}

		private async Task AtenderAsync()
		{
			var recebidos = new List<string>();
			try
			{
				using var cliente = await _listener.AcceptTcpClientAsync();
				Stream stream = cliente.GetStream();
				var leitor = new StreamReader(stream);
				var escritor = new StreamWriter(stream) { NewLine = "\r\n", AutoFlush = true };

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

					if (linha.StartsWith("STARTTLS", StringComparison.OrdinalIgnoreCase))
					{
						await escritor.WriteLineAsync("220 pronto para TLS");
						var ssl = new SslStream(stream);
						await ssl.AuthenticateAsServerAsync(_certificado);
						stream = ssl;
						leitor = new StreamReader(stream);
						escritor = new StreamWriter(stream) { NewLine = "\r\n", AutoFlush = true };
						continue;
					}

					emDados = linha.StartsWith("DATA", StringComparison.OrdinalIgnoreCase);
					await escritor.WriteLineAsync(Responder(linha, emDados));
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

		private static string Responder(string linha, bool iniciaDados)
		{
			if (iniciaDados)
				return "354 envie";
			if (linha.StartsWith("EHLO", StringComparison.OrdinalIgnoreCase))
				return "250-localhost\r\n250 STARTTLS";
			return linha.StartsWith("QUIT", StringComparison.OrdinalIgnoreCase) ? "221 tchau" : "250 ok";
		}

		public void Dispose()
		{
			_listener.Stop();
			ServicePointManager.ServerCertificateValidationCallback = _validacaoAnterior;
			_certificado.Dispose();
		}
	}
}
