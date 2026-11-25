using System.Collections.ObjectModel;
using AgendaTarefas.Data;
using AgendaTarefas.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AgendaTarefas.ViewModels;

public partial class TarefasViewModel : BaseViewModel
{
	private readonly AgendaDatabase _banco;
	private List<Tarefa> _todas = new();

	/// <summary>Filtro da aba: "Todas", "Pendentes" ou "Concluidas".</summary>
	[ObservableProperty]
	private string modo = "Todas";

	[ObservableProperty]
	private ObservableCollection<TarefaItemViewModel> tarefas = new();

	[ObservableProperty]
	private string textoBusca = string.Empty;

	[ObservableProperty]
	private bool apenasAtrasadas;

	[ObservableProperty]
	private bool listaVazia;

	public TarefasViewModel(AgendaDatabase banco)
	{
		_banco = banco;
		TituloPagina = "Tarefas";
	}

	[RelayCommand]
	public async Task CarregarAsync()
	{
		Ocupado = true;
		try
		{
			_todas = await _banco.ObterTarefasAsync();
			AplicarFiltros();
		}
		finally
		{
			Ocupado = false;
		}
	}

	partial void OnTextoBuscaChanged(string value) => AplicarFiltros();

	partial void OnApenasAtrasadasChanged(bool value) => AplicarFiltros();

	private void AplicarFiltros()
	{
		IEnumerable<Tarefa> consulta = _todas;

		if (Modo == "Pendentes")
			consulta = consulta.Where(t => !t.Concluida);
		else if (Modo == "Concluidas")
			consulta = consulta.Where(t => t.Concluida);

		if (ApenasAtrasadas)
			consulta = consulta.Where(t => t.Atrasada);

		if (!string.IsNullOrWhiteSpace(TextoBusca))
		{
			var termo = TextoBusca.Trim();
			consulta = consulta.Where(t =>
				t.Titulo.Contains(termo, StringComparison.OrdinalIgnoreCase)
				|| (t.Descricao ?? string.Empty).Contains(termo, StringComparison.OrdinalIgnoreCase)
				|| (t.Categoria?.Nome ?? string.Empty).Contains(termo, StringComparison.OrdinalIgnoreCase));
		}

		Tarefas = new ObservableCollection<TarefaItemViewModel>(
			consulta.Select(t => new TarefaItemViewModel(t, this)));
		ListaVazia = Tarefas.Count == 0;
	}

	public async Task AlternarConcluidaAsync(TarefaItemViewModel item)
	{
		item.Tarefa.Concluida = item.Concluida;
		await _banco.SalvarTarefaAsync(item.Tarefa);
		AplicarFiltros();
		await ExibirToastAsync(item.Concluida ? "Tarefa concluída." : "Tarefa reaberta.");
	}

	public Task AbrirDetalheAsync(TarefaItemViewModel item) =>
		Shell.Current.GoToAsync($"tarefadetalhe?id={item.Tarefa.Id}");

	public Task EditarAsync(TarefaItemViewModel item) =>
		Shell.Current.GoToAsync($"tarefaform?id={item.Tarefa.Id}");

	public async Task ExcluirAsync(TarefaItemViewModel item)
	{
		if (!await ConfirmarAsync("Excluir tarefa", $"Deseja excluir \"{item.Tarefa.Titulo}\"?"))
			return;

		await _banco.ExcluirTarefaAsync(item.Tarefa);
		_todas.Remove(item.Tarefa);
		AplicarFiltros();
		await ExibirSnackbarAsync("Tarefa excluída.");
	}

	[RelayCommand]
	private Task NovaAsync() => Shell.Current.GoToAsync("tarefaform");
}
