using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace ListaDeTarefa.Infrastructure.Notificacoes
{
	public interface ISmtpEnviador
	{
		Task EnviarAsync(MailMessage mensagem, CancellationToken cancellationToken = default);
	}

	public class SmtpEnviador(IOptions<EmailOptions> options) : ISmtpEnviador
	{
		private readonly EmailOptions _options = options.Value;

		public async Task EnviarAsync(MailMessage mensagem, CancellationToken cancellationToken = default)
		{
			using var cliente = new SmtpClient(_options.Host, _options.Porta)
			{
				EnableSsl = _options.UsarSsl,
				Credentials = new NetworkCredential(_options.Usuario, _options.Senha)
			};

			await cliente.SendMailAsync(mensagem, cancellationToken);
		}
	}
}
