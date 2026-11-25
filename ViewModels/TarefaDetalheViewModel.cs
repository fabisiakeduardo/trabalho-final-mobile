using AgendaTarefas.Data;
using AgendaTarefas.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AgendaTarefas.ViewModels;

[QueryProperty(nameof(TarefaId), "id")]
public partial class TarefaDetalheViewModel : BaseViewModel
{
	private readonly AgendaDatabase _banco;
	private Tarefa? _tarefa;
	private bool _carregado;

	[ObservableProperty]
	private int tarefaId;

	[ObservableProperty]
	private string tituloTarefa = string.Empty;

	[ObservableProperty]
	private string descricao = string.Empty;

	[ObservableProperty]
	private bool temDescricao;

	[ObservableProperty]
	private string dataLimiteTexto = string.Empty;

	[ObservableProperty]
	private string criadoEmTexto = string.Empty;

	[ObservableProperty]
	private string categoriaNome = string.Empty;

	[ObservableProperty]
	private Color categoriaCor = Colors.Gray;

	[ObservableProperty]
	private string prioridadeNome = string.Empty;

	[ObservableProperty]
	private Color prioridadeCor = Colors.Gray;

	[ObservableProperty]
	private string statusTexto = string.Empty;

	[ObservableProperty]
	private Color corStatus = Colors.Gray;

	public TarefaDetalheViewModel(AgendaDatabase banco)
	{
		_banco = banco;
		TituloPagina = "Detalhes da tarefa";
	}

	partial void OnTarefaIdChanged(int value) => _ = CarregarAsync();

	public async Task GarantirCarregadoAsync()
	{
		if (!_carregado)
			await CarregarAsync();
	}

	public async Task CarregarAsync()
	{
		_carregado = true;
		_tarefa = await _banco.ObterTarefaAsync(TarefaId);
		if (_tarefa is null)
		{
			await Shell.Current.GoToAsync("..");
			return;
		}

		TituloTarefa = _tarefa.Titulo;
		Descricao = _tarefa.Descricao ?? string.Empty;
		TemDescricao = !string.IsNullOrWhiteSpace(_tarefa.Descricao);
		DataLimiteTexto = _tarefa.DataLimite.ToString("dd/MM/yyyy");
		CriadoEmTexto = _tarefa.CriadoEm.ToString("dd/MM/yyyy HH:mm");
		CategoriaNome = _tarefa.Categoria?.Nome ?? "Sem categoria";
		CategoriaCor = _tarefa.Categoria?.CorObjeto ?? Colors.Gray;
		PrioridadeNome = _tarefa.Prioridade?.Nome ?? "Sem prioridade";
		PrioridadeCor = _tarefa.Prioridade?.CorObjeto ?? Colors.Gray;

		StatusTexto = _tarefa.Concluida ? "Concluída" : _tarefa.Atrasada ? "Atrasada" : "Pendente";
		CorStatus = _tarefa.Concluida
			? Color.FromArgb("#43A047")
			: _tarefa.Atrasada ? Color.FromArgb("#E53935") : Color.FromArgb("#FB8C00");
	}

	[RelayCommand]
	private async Task EditarAsync()
	{
		await Shell.Current.GoToAsync("..");
		await Shell.Current.GoToAsync($"tarefaform?id={TarefaId}");
	}

	[RelayCommand]
	private async Task ExcluirAsync()
	{
		if (_tarefa is null || !await ConfirmarAsync("Excluir tarefa", $"Deseja excluir \"{_tarefa.Titulo}\"?"))
			return;

		await _banco.ExcluirTarefaAsync(_tarefa);
		await ExibirSnackbarAsync("Tarefa excluída.");
		await Shell.Current.GoToAsync("..");
	}

	[RelayCommand]
	private Task FecharAsync() => Shell.Current.GoToAsync("..");
}
