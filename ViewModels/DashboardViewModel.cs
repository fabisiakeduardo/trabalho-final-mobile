using System.Collections.ObjectModel;
using AgendaTarefas.Data;
using AgendaTarefas.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AgendaTarefas.ViewModels;

public partial class DashboardViewModel : BaseViewModel
{
	private readonly AgendaDatabase _banco;

	[ObservableProperty]
	private int totalTarefas;

	[ObservableProperty]
	private int pendentes;

	[ObservableProperty]
	private int concluidas;

	[ObservableProperty]
	private int atrasadas;

	[ObservableProperty]
	private ObservableCollection<Tarefa> proximasTarefas = new();

	[ObservableProperty]
	private bool semProximas;

	public DashboardViewModel(AgendaDatabase banco)
	{
		_banco = banco;
		TituloPagina = "Agenda de Tarefas";
	}

	[RelayCommand]
	public async Task CarregarAsync()
	{
		Ocupado = true;
		try
		{
			var tarefas = await _banco.ObterTarefasAsync();

			TotalTarefas = tarefas.Count;
			Pendentes = tarefas.Count(t => !t.Concluida);
			Concluidas = tarefas.Count(t => t.Concluida);
			Atrasadas = tarefas.Count(t => t.Atrasada);

			var proximas = tarefas
				.Where(t => !t.Concluida)
				.OrderBy(t => t.DataLimite)
				.Take(5)
				.ToList();

			ProximasTarefas = new ObservableCollection<Tarefa>(proximas);
			SemProximas = proximas.Count == 0;
		}
		finally
		{
			Ocupado = false;
		}
	}

	[RelayCommand]
	private Task NovaTarefaAsync() => Shell.Current.GoToAsync("tarefaform");

	[RelayCommand]
	private Task VerTarefasAsync() => Shell.Current.GoToAsync("//tarefas");
}
