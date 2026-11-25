using System.Collections.ObjectModel;
using AgendaTarefas.Data;
using AgendaTarefas.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AgendaTarefas.ViewModels;

public partial class CategoriasViewModel : BaseViewModel
{
	private readonly AgendaDatabase _banco;
	private List<Categoria> _todas = new();

	[ObservableProperty]
	private ObservableCollection<Categoria> categorias = new();

	[ObservableProperty]
	private string textoBusca = string.Empty;

	[ObservableProperty]
	private bool listaVazia;

	public CategoriasViewModel(AgendaDatabase banco)
	{
		_banco = banco;
		TituloPagina = "Categorias";
	}

	[RelayCommand]
	public async Task CarregarAsync()
	{
		Ocupado = true;
		try
		{
			_todas = await _banco.ObterCategoriasAsync();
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
		IEnumerable<Categoria> consulta = _todas;

		if (!string.IsNullOrWhiteSpace(TextoBusca))
			consulta = consulta.Where(c =>
				c.Nome.Contains(TextoBusca.Trim(), StringComparison.OrdinalIgnoreCase));

		Categorias = new ObservableCollection<Categoria>(consulta);
		ListaVazia = Categorias.Count == 0;
	}

	[RelayCommand]
	private Task NovaAsync() => Shell.Current.GoToAsync("categoriaform");

	[RelayCommand]
	private Task EditarAsync(Categoria categoria) =>
		Shell.Current.GoToAsync($"categoriaform?id={categoria.Id}");

	[RelayCommand]
	private async Task ExcluirAsync(Categoria categoria)
	{
		var vinculadas = await _banco.ContarTarefasDaCategoriaAsync(categoria.Id);
		if (vinculadas > 0)
		{
			await ExibirAvisoAsync(
				"Não é possível excluir",
				$"A categoria \"{categoria.Nome}\" está vinculada a {vinculadas} tarefa(s).");
			return;
		}

		if (!await ConfirmarAsync("Excluir categoria", $"Deseja excluir \"{categoria.Nome}\"?"))
			return;

		await _banco.ExcluirCategoriaAsync(categoria);
		await CarregarAsync();
		await ExibirSnackbarAsync("Categoria excluída.");
	}
}
