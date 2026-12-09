using ListaDeTarefa.Domain.Entities.Base;
using ListaDeTarefa.Domain.Enumerables;

namespace ListaDeTarefa.Domain.Entities
{
	public class Pessoa : EntityBase
	{
		public string Nome { get; private set; } = string.Empty;
		public string Sobrenome { get; private set; } = string.Empty;
		public string Email { get; private set; } = string.Empty;
		public string Telefone { get; private set; } = string.Empty;
		public string WhatsApp { get; private set; } = string.Empty;
		public DateTimeOffset DataNascimento { get; private set; }
		public TipoPessoa TipoPessoa { get; private set; }
		public ICollection<Tarefa> Tarefas { get; private set; } = new List<Tarefa>();
		public Pessoa() { }

		public static Pessoa Criar(string nome, string sobrenome, string email, string telefone, string whatsapp, DateTimeOffset dataNascimento, TipoPessoa tipoPessoa)
		{
			if (string.IsNullOrWhiteSpace(nome))
				throw new ArgumentException("O nome não pode ser vazio.", nameof(nome));
			if (string.IsNullOrWhiteSpace(sobrenome))
				throw new ArgumentException("O sobrenome não pode ser vazio.", nameof(sobrenome));
			if (string.IsNullOrWhiteSpace(email))
				throw new ArgumentException("O email não pode ser vazio.", nameof(email));
			if (string.IsNullOrWhiteSpace(telefone))
				throw new ArgumentException("O telefone não pode ser vazio.", nameof(telefone));
			if (string.IsNullOrWhiteSpace(whatsapp))
				throw new ArgumentException("O WhatsApp não pode ser vazio.", nameof(whatsapp));

			return new Pessoa { Nome = nome, Sobrenome = sobrenome, Email = email, Telefone = telefone, WhatsApp = whatsapp, DataNascimento = dataNascimento, TipoPessoa = tipoPessoa };
		}

		public void Atualizar(string nome, string sobrenome, string email, string telefone, string whatsapp, DateTimeOffset dataNascimento)
		{
			if (string.IsNullOrWhiteSpace(nome))
				throw new ArgumentException("O nome não pode ser vazio.", nameof(nome));
			if (string.IsNullOrWhiteSpace(sobrenome))
				throw new ArgumentException("O sobrenome não pode ser vazio.", nameof(sobrenome));
			if (string.IsNullOrWhiteSpace(email))
				throw new ArgumentException("O email não pode ser vazio.", nameof(email));
			if (string.IsNullOrWhiteSpace(telefone))
				throw new ArgumentException("O telefone não pode ser vazio.", nameof(telefone));
			if (string.IsNullOrWhiteSpace(whatsapp))
				throw new ArgumentException("O WhatsApp não pode ser vazio.", nameof(whatsapp));

			Nome = nome;
			Sobrenome = sobrenome;
			Email = email;
			Telefone = telefone;
			WhatsApp = whatsapp;
			DataNascimento = dataNascimento;
			DataAtualizacao = DateTimeOffset.UtcNow;
		}
	}
}
