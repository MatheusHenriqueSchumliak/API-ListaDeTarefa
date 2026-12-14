using ListaDeTarefa.Application.DTOs.Tarefa;

namespace ListaDeTarefa.Application.Interfaces.IService
{
	public interface ITarefaService
	{
		Task<IEnumerable<TarefaDto>> BuscarTodos();
		Task<TarefaDto?> BuscarPorId(Guid id);
		Task<TarefaDto> Adicionar(TarefaCreateDto createDto);
		Task Atualizar(Guid id, TarefaUpdateDto updateDto);
		Task Concluir(Guid id);
		Task AtribuirPessoa(Guid tarefaId, Guid pessoaId);
		Task Remover(Guid id);

		Task<TarefaDto?> BuscarPorDescricao(string descricao);
	}
}
