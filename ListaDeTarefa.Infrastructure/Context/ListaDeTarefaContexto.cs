using ListaDeTarefa.Infrastructure.Mapping;
using ListaDeTarefa.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ListaDeTarefa.Infrastructure.Context
{
	public class ListaDeTarefaContexto(DbContextOptions<ListaDeTarefaContexto> options) : DbContext(options)
	{
		public DbSet<Tarefa> Tarefas { get; set; }
		public DbSet<Pessoa> Pessoas { get; set; }
		public DbSet<RelatorioSemanal> RelatoriosSemanais { get; set; }
		public DbSet<EstatisticaTarefa> EstatisticasTarefa { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(typeof(ListaDeTarefaContexto).Assembly);

			base.OnModelCreating(modelBuilder);

			modelBuilder.ApplyConfiguration(new TarefaMapping());

		}
	}
}
