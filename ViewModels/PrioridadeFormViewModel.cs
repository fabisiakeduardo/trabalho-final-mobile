using AgendaTarefas.Data;
using AgendaTarefas.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AgendaTarefas.ViewModels;

[QueryProperty(nameof(PrioridadeId), "id")]
public partial class PrioridadeFormViewModel : BaseViewModel
{
	private readonly AgendaDatabase _banco;
	private Prioridade? _prioridade;
	private bool _carregado;

	[ObservableProperty]
	private int prioridadeId;

	[ObservableProperty]
	private string nome = string.Empty;

	[ObservableProperty]
	private string nivelTexto = "1";

	[ObservableProperty]
	private bool ativa = true;

	[ObservableProperty]
	private List<OpcaoCor> cores = new();

	[ObservableProperty]
	private string erroNome = string.Empty;

	[ObservableProperty]
	private string erroNivel = string.Empty;

	[ObservableProperty]
	private string erroCor = string.Empty;

	public PrioridadeFormViewModel(AgendaDatabase banco)
	{
		_banco = banco;
		TituloPagina = "Nova prioridade";
	}

	partial void OnPrioridadeIdChanged(int value) => _ = CarregarAsync();

	partial void OnNomeChanged(string value) => ErroNome = string.Empty;

	partial void OnNivelTextoChanged(string value) => ErroNivel = string.Empty;

	public async Task GarantirCarregadoAsync()
	{
		if (!_carregado)
			await CarregarAsync();
	}

	public async Task CarregarAsync()
	{
		_carregado = true;
		_prioridade = PrioridadeId > 0 ? await _banco.ObterPrioridadeAsync(PrioridadeId) : null;
		TituloPagina = _prioridade is null ? "Nova prioridade" : "Editar prioridade";

		Cores = CategoriaFormViewModel.PaletaCores
			.Select(c => new OpcaoCor(c.Nome, c.Hex))
			.ToList();

		if (_prioridade is not null)
		{
			Nome = _prioridade.Nome;
			NivelTexto = _prioridade.Nivel.ToString();
			Ativa = _prioridade.Ativa;
			var atual = Cores.FirstOrDefault(c =>
				c.Hex.Equals(_prioridade.Cor, StringComparison.OrdinalIgnoreCase));
			if (atual is not null)
				atual.Selecionada = true;
		}
		else
		{
			Cores[7].Selecionada = true;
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

		ErroNivel = !int.TryParse(NivelTexto, out var nivel) || nivel < 1 || nivel > 10
			? "O nível deve ser um número entre 1 e 10."
			: string.Empty;

		ErroCor = Cores.All(c => !c.Selecionada) ? "Selecione uma cor." : string.Empty;

		if (ErroNome.Length + ErroNivel.Length + ErroCor.Length > 0)
		{
			await ExibirToastAsync("Corrija os campos destacados.");
			return;
		}

		var prioridade = _prioridade ?? new Prioridade();
		prioridade.Nome = Nome.Trim();
		prioridade.Nivel = nivel;
		prioridade.Ativa = Ativa;
		prioridade.Cor = Cores.First(c => c.Selecionada).Hex;

		await _banco.SalvarPrioridadeAsync(prioridade);
		await ExibirToastAsync(_prioridade is null ? "Prioridade criada." : "Prioridade atualizada.");
		await Shell.Current.GoToAsync("..");
	}

	[RelayCommand]
	private Task CancelarAsync() => Shell.Current.GoToAsync("..");
}
