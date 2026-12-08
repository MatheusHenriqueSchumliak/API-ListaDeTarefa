using ListaDeTarefa.Application.Interfaces;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace ListaDeTarefa.Infrastructure.Jobs
{
    public abstract class BaseJob(ILogger logger) : IJob
    {
        #region Construtor
        protected readonly ILogger _logger = logger;
        #endregion Construtor

        public abstract string Nome { get; }

        protected abstract Task ExecutarJobAsync(CancellationToken cancellationToken);

        public async Task ExecutarAsync(CancellationToken cancellationToken)
        {
            var cronometro = Stopwatch.StartNew();
            if (_logger.IsEnabled(LogLevel.Information))
                _logger.LogInformation("Job {Nome} iniciado.", Nome);

            try
            {
                await ExecutarJobAsync(cancellationToken);
                if (_logger.IsEnabled(LogLevel.Information))
                    _logger.LogInformation("Job {Nome} finalizado com sucesso em {Duracao} ms.", Nome, cronometro.ElapsedMilliseconds);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                if (_logger.IsEnabled(LogLevel.Warning))
                    _logger.LogWarning("Job {Nome} cancelado após {Duracao} ms.", Nome, cronometro.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                if (_logger.IsEnabled(LogLevel.Error))
                    _logger.LogError(ex, "Job {Nome} falhou após {Duracao} ms.", Nome, cronometro.ElapsedMilliseconds);
            }
        }
    }
}
