using SQLite;

namespace AgendaTarefas.Models;

[Table("Categorias")]
public class Categoria
{
	[PrimaryKey, AutoIncrement]
	public int Id { get; set; }

	[NotNull, MaxLength(60)]
	public string Nome { get; set; } = string.Empty;

	[MaxLength(9)]
	public string Cor { get; set; } = "#1E88E5";

	public bool Ativa { get; set; } = true;

	[Ignore]
	public Color CorObjeto => Color.FromArgb(Cor);
}
