using AgendaTarefas.Data;
using AgendaTarefas.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AgendaTarefas.ViewModels;

[QueryProperty(nameof(CategoriaId), "id")]
public partial class CategoriaFormViewModel : BaseViewModel
{
	public static readonly (string Nome, string Hex)[] PaletaCores =
	{
		("Vermelho", "#E53935"),
		("Laranja", "#FB8C00"),
		("Âmbar", "#F9A825"),
		("Verde", "#43A047"),
		("Petróleo", "#00897B"),
		("Azul", "#1E88E5"),
		("Roxo", "#8E24AA"),
		("Rosa", "#D81B60"),
		("Marrom", "#6D4C41"),
		("Cinza", "#607D8B"),
	};

	private readonly AgendaDatabase _banco;
	private Categoria? _categoria;
	private bool _carregado;

	[ObservableProperty]
	private int categoriaId;

	[ObservableProperty]
	private string nome = string.Empty;

	[ObservableProperty]
	private bool ativa = true;

	[ObservableProperty]
	private List<OpcaoCor> cores = new();

	[ObservableProperty]
	private string erroNome = string.Empty;

	[ObservableProperty]
	private string erroCor = string.Empty;

	public CategoriaFormViewModel(AgendaDatabase banco)
	{
		_banco = banco;
		TituloPagina = "Nova categoria";
	}

	partial void OnCategoriaIdChanged(int value) => _ = CarregarAsync();

	partial void OnNomeChanged(string value) => ErroNome = string.Empty;

	public async Task GarantirCarregadoAsync()
	{
		if (!_carregado)
			await CarregarAsync();
	}

	public async Task CarregarAsync()
	{
		_carregado = true;
		_categoria = CategoriaId > 0 ? await _banco.ObterCategoriaAsync(CategoriaId) : null;
		TituloPagina = _categoria is null ? "Nova categoria" : "Editar categoria";

		Cores = PaletaCores.Select(c => new OpcaoCor(c.Nome, c.Hex)).ToList();

		if (_categoria is not null)
		{
			Nome = _categoria.Nome;
			Ativa = _categoria.Ativa;
			var atual = Cores.FirstOrDefault(c =>
				c.Hex.Equals(_categoria.Cor, StringComparison.OrdinalIgnoreCase));
			if (atual is not null)
				atual.Selecionada = true;
		}
		else
		{
			Cores[5].Selecionada = true;
		}
	}

	[RelayCommand]
	private void SelecionarCor(OpcaoCor opcao)
	{
		foreach (var cor in Cores)
			cor.Selecionada = false;
		opcao.Selecionada = true;
		ErroCor = string.Empty;
	}

	[RelayCommand]
	private async Task SalvarAsync()
	{
		ErroNome = string.IsNullOrWhiteSpace(Nome)
			? "Informe um nome."
			: Nome.Trim().Length < 3 ? "O nome precisa de ao menos 3 caracteres." : string.Empty;
		ErroCor = Cores.All(c => !c.Selecionada) ? "Selecione uma cor." : string.Empty;

		if (ErroNome.Length + ErroCor.Length > 0)
		{
			await ExibirToastAsync("Corrija os campos destacados.");
			return;
		}

		var categoria = _categoria ?? new Categoria();
		categoria.Nome = Nome.Trim();
		categoria.Ativa = Ativa;
		categoria.Cor = Cores.First(c => c.Selecionada).Hex;

		await _banco.SalvarCategoriaAsync(categoria);
		await ExibirToastAsync(_categoria is null ? "Categoria criada." : "Categoria atualizada.");
		await Shell.Current.GoToAsync("..");
	}

	[RelayCommand]
	private Task CancelarAsync() => Shell.Current.GoToAsync("..");
}
