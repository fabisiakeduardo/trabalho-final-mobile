using AgendaTarefas.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AgendaTarefas.ViewModels;

/// <summary>
/// Wrapper observável de Prioridade usado para montar o grupo de RadioButtons
/// do formulário de tarefas.
/// </summary>
public partial class OpcaoPrioridade : ObservableObject
{
	public OpcaoPrioridade(Prioridade prioridade)
	{
		Prioridade = prioridade;
	}

	public Prioridade Prioridade { get; }

	public string Nome => Prioridade.Nome;

	public Color Cor => Prioridade.CorObjeto;

	public Action? AoSelecionar { get; set; }

	[ObservableProperty]
	private bool selecionada;

	partial void OnSelecionadaChanged(bool value)
	{
		if (value)
			AoSelecionar?.Invoke();
	}
}
