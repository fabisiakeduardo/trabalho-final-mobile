using SQLite;

namespace AgendaTarefas.Models;

[Table("Prioridades")]
public class Prioridade
{
	[PrimaryKey, AutoIncrement]
	public int Id { get; set; }

	[NotNull, MaxLength(60)]
	public string Nome { get; set; } = string.Empty;

	public int Nivel { get; set; } = 1;

	[MaxLength(9)]
	public string Cor { get; set; } = "#607D8B";

	public bool Ativa { get; set; } = true;

	[Ignore]
	public Color CorObjeto => Color.FromArgb(Cor);
}
