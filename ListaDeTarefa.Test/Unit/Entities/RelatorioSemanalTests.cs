using ListaDeTarefa.Domain.Entities;
using Xunit;

namespace ListaDeTarefa.Test.Unit.Entities
{
	public class RelatorioSemanalTests
	{
		private static readonly DateTimeOffset _inicio = new(2025, 6, 2, 3, 0, 0, TimeSpan.Zero);

		[Fact]
		public void Criar_DeveRetornarRelatorioComDadosEmUtc()
		{
			var inicioLocal = new DateTimeOffset(2025, 6, 2, 0, 0, 0, TimeSpan.FromHours(-3));

			var relatorio = RelatorioSemanal.Criar(inicioLocal, inicioLocal.AddDays(7), 4, 3, 1, 75m, 12.5m);

			Assert.Equal(_inicio, relatorio.InicioSemana);
			Assert.Equal(TimeSpan.Zero, relatorio.InicioSemana.Offset);
			Assert.Equal(_inicio.AddDays(7), relatorio.FimSemana);
			Assert.Equal(4, relatorio.TotalCriadas);
			Assert.Equal(3, relatorio.TotalConcluidas);
			Assert.Equal(1, relatorio.TotalPendentes);
			Assert.Equal(75m, relatorio.TaxaConclusao);
			Assert.Equal(12.5m, relatorio.TempoMedioConclusaoHoras);
		}

		[Fact]
		public void Criar_DeveAceitarLimitesDaTaxa()
		{
			Assert.Equal(0m, RelatorioSemanal.Criar(_inicio, _inicio.AddDays(7), 0, 0, 0, 0m, 0m).TaxaConclusao);
			Assert.Equal(100m, RelatorioSemanal.Criar(_inicio, _inicio.AddDays(7), 1, 1, 0, 100m, 0m).TaxaConclusao);
		}

		[Theory]
		[InlineData(0, 1, 1, 50, 1, "fimSemana")]
		[InlineData(-1, 1, 1, 1, 1, "fimSemana")]
		[InlineData(7, -1, 1, 1, 1, "totalCriadas")]
		[InlineData(7, 1, -1, 1, 1, "totalConcluidas")]
		[InlineData(7, 1, 1, -1, 1, "totalPendentes")]
		[InlineData(7, 1, 1, 1, -1, "tempoMedioConclusaoHoras")]
		public void Criar_DeveLancarExcecao_QuandoValorInvalido(int dias, int criadas, int concluidas, int pendentes, int tempo, string parametro)
		{
			var excecao = Assert.Throws<ArgumentException>(() =>
				RelatorioSemanal.Criar(_inicio, _inicio.AddDays(dias), criadas, concluidas, pendentes, 50m, tempo));

			Assert.Equal(parametro, excecao.ParamName);
		}

		[Theory]
		[InlineData(-0.01)]
		[InlineData(100.01)]
		public void Criar_DeveLancarExcecao_QuandoTaxaForaDoIntervalo(double taxa)
		{
			var excecao = Assert.Throws<ArgumentException>(() =>
				RelatorioSemanal.Criar(_inicio, _inicio.AddDays(7), 1, 1, 0, (decimal)taxa, 0m));

			Assert.Equal("taxaConclusao", excecao.ParamName);
		}

		[Fact]
		public void ConstrutorPadrao_DeveCriarInstancia()
		{
			Assert.NotNull(new RelatorioSemanal());
		}
	}
}
