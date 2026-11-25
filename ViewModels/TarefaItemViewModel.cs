using AgendaTarefas.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AgendaTarefas.ViewModels;

/// <summary>
/// Item da lista de tarefas. Encapsula a Tarefa para que o CheckBox de
/// "concluída" persista a alteração no banco sem recarregar a tela.
/// </summary>
public partial class TarefaItemViewModel : ObservableObject
{
	private readonly TarefasViewModel _lista;

	public TarefaItemViewModel(Tarefa tarefa, TarefasViewModel lista)
	{
		Tarefa = tarefa;
		_lista = lista;
		concluida = tarefa.Concluida;
	}

	public Tarefa Tarefa { get; }

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(StatusTexto))]
	[NotifyPropertyChangedFor(nameof(CorStatus))]
	[NotifyPropertyChangedFor(nameof(Decoracao))]
	[NotifyPropertyChangedFor(nameof(Atrasada))]
	private bool concluida;

	partial void OnConcluidaChanged(bool value)
	{
		if (value != Tarefa.Concluida)
			_ = _lista.AlternarConcluidaAsync(this);
	}

	public string Titulo => Tarefa.Titulo;

	public string Descricao => Tarefa.Descricao ?? string.Empty;

	public bool TemDescricao => !string.IsNullOrWhiteSpace(Tarefa.Descricao);

	public string DataLimiteTexto => Tarefa.DataLimite.ToString("dd/MM/yyyy");

	public string CategoriaNome => Tarefa.Categoria?.Nome ?? "Sem categoria";

	public Color CategoriaCor => Tarefa.Categoria?.CorObjeto ?? Colors.Gray;

	public string PrioridadeNome => Tarefa.Prioridade?.Nome ?? "Sem prioridade";

	public Color PrioridadeCor => Tarefa.Prioridade?.CorObjeto ?? Colors.Gray;

	public bool Atrasada => !Concluida && Tarefa.DataLimite.Date < DateTime.Today;

	public string StatusTexto => Concluida ? "Concluída" : Atrasada ? "Atrasada" : "Pendente";

	public Color CorStatus => Concluida
		? Color.FromArgb("#43A047")
		: Atrasada ? Color.FromArgb("#E53935") : Color.FromArgb("#FB8C00");

	public TextDecorations Decoracao => Concluida
		? TextDecorations.Strikethrough
		: TextDecorations.None;

	[RelayCommand]
	private Task AbrirDetalheAsync() => _lista.AbrirDetalheAsync(this);

	[RelayCommand]
	private Task EditarAsync() => _lista.EditarAsync(this);

	[RelayCommand]
	private Task ExcluirAsync() => _lista.ExcluirAsync(this);
}
