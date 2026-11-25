using SQLite;

namespace AgendaTarefas.Models;

[Table("Tarefas")]
public class Tarefa
{
	[PrimaryKey, AutoIncrement]
	public int Id { get; set; }

	[NotNull, MaxLength(120)]
	public string Titulo { get; set; } = string.Empty;

	[MaxLength(500)]
	public string? Descricao { get; set; }

	public DateTime DataLimite { get; set; } = DateTime.Today.AddDays(1);

	public bool Concluida { get; set; }

	[Indexed]
	public int CategoriaId { get; set; }

	[Indexed]
	public int PrioridadeId { get; set; }

	public DateTime CriadoEm { get; set; } = DateTime.Now;

	[Ignore]
	public Categoria? Categoria { get; set; }

	[Ignore]
	public Prioridade? Prioridade { get; set; }

	[Ignore]
	public bool Atrasada => !Concluida && DataLimite.Date < DateTime.Today;
}
