using ListaDeTarefa.Application.Interfaces.IRepository;
using ListaDeTarefa.Infrastructure.Context;
using ListaDeTarefa.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ListaDeTarefa.Infrastructure.Repository
{
    public class RelatorioSemanalRepository : GenericRepository<RelatorioSemanal>, IRelatorioSemanalRepository
    {
        #region Construtor
        public RelatorioSemanalRepository(ListaDeTarefaContexto context) : base(context) { }
        #endregion Construtor

        public async Task<RelatorioSemanal?> BuscarPorInicioSemana(DateTimeOffset inicioSemana)
        {
            var inicioUtc = inicioSemana.ToUniversalTime();
            return await _dbSet.FirstOrDefaultAsync(r => r.InicioSemana == inicioUtc);
        }

        public async Task<RelatorioSemanal?> BuscarUltimo()
        {
            return await _dbSet.OrderByDescending(r => r.InicioSemana).FirstOrDefaultAsync();
        }
    }
}
