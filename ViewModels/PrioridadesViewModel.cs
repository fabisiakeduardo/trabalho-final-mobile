using System.Collections.ObjectModel;
using AgendaTarefas.Data;
using AgendaTarefas.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AgendaTarefas.ViewModels;

public partial class PrioridadesViewModel : BaseViewModel
{
	private readonly AgendaDatabase _banco;
	private List<Prioridade> _todas = new();

	[ObservableProperty]
	private ObservableCollection<Prioridade> prioridades = new();

	[ObservableProperty]
	private string textoBusca = string.Empty;

	[ObservableProperty]
	private bool listaVazia;

	public PrioridadesViewModel(AgendaDatabase banco)
	{
		_banco = banco;
		TituloPagina = "Prioridades";
	}

	[RelayCommand]
	public async Task CarregarAsync()
	{
		Ocupado = true;
		try
		{
			_todas = await _banco.ObterPrioridadesAsync();
			AplicarFiltros();
		}
		finally
		{
			Ocupado = false;
		}
	}

	partial void OnTextoBuscaChanged(string value) => AplicarFiltros();

	private void AplicarFiltros()
	{
		IEnumerable<Prioridade> consulta = _todas;

		if (!string.IsNullOrWhiteSpace(TextoBusca))
			consulta = consulta.Where(p =>
				p.Nome.Contains(TextoBusca.Trim(), StringComparison.OrdinalIgnoreCase));

		Prioridades = new ObservableCollection<Prioridade>(consulta);
		ListaVazia = Prioridades.Count == 0;
	}

	[RelayCommand]
	private Task NovaAsync() => Shell.Current.GoToAsync("prioridadeform");

	[RelayCommand]
	private Task EditarAsync(Prioridade prioridade) =>
		Shell.Current.GoToAsync($"prioridadeform?id={prioridade.Id}");

	[RelayCommand]
	private async Task ExcluirAsync(Prioridade prioridade)
	{
		var vinculadas = await _banco.ContarTarefasDaPrioridadeAsync(prioridade.Id);
		if (vinculadas > 0)
		{
			await ExibirAvisoAsync(
				"Não é possível excluir",
				$"A prioridade \"{prioridade.Nome}\" está vinculada a {vinculadas} tarefa(s).");
			return;
		}

		if (!await ConfirmarAsync("Excluir prioridade", $"Deseja excluir \"{prioridade.Nome}\"?"))
			return;

		await _banco.ExcluirPrioridadeAsync(prioridade);
		await CarregarAsync();
		await ExibirSnackbarAsync("Prioridade excluída.");
	}
}
