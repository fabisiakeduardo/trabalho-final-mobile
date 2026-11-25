using CommunityToolkit.Mvvm.ComponentModel;

namespace AgendaTarefas.ViewModels;

/// <summary>
/// Opção de cor da paleta usada nos formulários de Categoria e Prioridade.
/// </summary>
public partial class OpcaoCor : ObservableObject
{
	public OpcaoCor(string nome, string hex)
	{
		Nome = nome;
		Hex = hex;
	}

	public string Nome { get; }

	public string Hex { get; }

	public Color Cor => Color.FromArgb(Hex);

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(Borda))]
	[NotifyPropertyChangedFor(nameof(EspessuraBorda))]
	[NotifyPropertyChangedFor(nameof(Marcador))]
	private bool selecionada;

	public Color Borda => Colors.Black;

	public double EspessuraBorda => Selecionada ? 3 : 0;

	public string Marcador => Selecionada ? "✓" : string.Empty;
}
