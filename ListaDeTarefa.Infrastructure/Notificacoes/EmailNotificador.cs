using System.Net.Mail;
using ListaDeTarefa.Application.Interfaces;
using ListaDeTarefa.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ListaDeTarefa.Infrastructure.Notificacoes
{
	public class EmailNotificador(IOptions<EmailOptions> options, ISmtpEnviador enviador, ILogger<EmailNotificador> logger) : INotificador
	{
		#region Construtor
		private readonly EmailOptions _options = options.Value;
		private readonly ISmtpEnviador _enviador = enviador;
		private readonly ILogger<EmailNotificador> _logger = logger;
		#endregion

		public async Task EnviarAsync(Pessoa pessoa, string mensagem, CancellationToken cancellationToken = default)
		{
			if (string.IsNullOrWhiteSpace(_options.Host) || string.IsNullOrWhiteSpace(_options.Remetente))
				throw new InvalidOperationException("Configuração de e-mail incompleta (Host e Remetente são obrigatórios).");

			using var email = new MailMessage(_options.Remetente, pessoa.Email, "Nova tarefa atribuída", mensagem);

			await _enviador.EnviarAsync(email, cancellationToken);

			if (_logger.IsEnabled(LogLevel.Information))
				_logger.LogInformation("E-mail enviado para a pessoa {PessoaId}.", pessoa.Id);
		}
	}
}
