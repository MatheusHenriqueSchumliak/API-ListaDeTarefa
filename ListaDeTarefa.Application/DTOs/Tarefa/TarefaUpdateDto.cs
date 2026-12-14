using System.Text.Json.Serialization;

namespace ListaDeTarefa.Application.DTOs.Tarefa
{
	[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
	public class TarefaUpdateDto
	{
		public string Descricao { get; set; } = string.Empty;
	}
}
