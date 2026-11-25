using AgendaTarefas.Data;
using AgendaTarefas.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AgendaTarefas.ViewModels;

[QueryProperty(nameof(TarefaId), "id")]
public partial class TarefaFormViewModel : BaseViewModel
{
	private readonly AgendaDatabase _banco;
	private Tarefa? _tarefa;
	private bool _carregado;

	[ObservableProperty]
	private int tarefaId;

	[ObservableProperty]
	private string tituloTarefa = string.Empty;

	[ObservableProperty]
	private string? descricao;

	[ObservableProperty]
	private DateTime dataLimite = DateTime.Today.AddDays(1);

	[ObservableProperty]
	private bool concluida;

	[ObservableProperty]
	private List<Categoria> categorias = new();

	[ObservableProperty]
	private Categoria? categoriaSelecionada;

	[ObservableProperty]
	private List<OpcaoPrioridade> prioridades = new();

	[ObservableProperty]
	private string erroTitulo = string.Empty;

	[ObservableProperty]
	private string erroCategoria = string.Empty;

	[ObservableProperty]
	private string erroPrioridade = string.Empty;

	public TarefaFormViewModel(AgendaDatabase banco)
	{
		_banco = banco;
		TituloPagina = "Nova tarefa";
	}

	partial void OnTarefaIdChanged(int value) => _ = CarregarAsync();

	partial void OnTituloTarefaChanged(string value) => ErroTitulo = string.Empty;

	partial void OnCategoriaSelecionadaChanged(Categoria? value) => ErroCategoria = string.Empty;

	public async Task GarantirCarregadoAsync()
	{
		if (!_carregado)
			await CarregarAsync();
	}

	public async Task CarregarAsync()
	{
		_carregado = true;
		_tarefa = TarefaId > 0 ? await _banco.ObterTarefaAsync(TarefaId) : null;

		Categorias = await _banco.ObterCategoriasAsync();
		Prioridades = (await _banco.ObterPrioridadesAsync())
			.Select(p => new OpcaoPrioridade(p))
			.ToList();
		foreach (var opcao in Prioridades)
			opcao.AoSelecionar = () => ErroPrioridade = string.Empty;

		TituloPagina = _tarefa is null ? "Nova tarefa" : "Editar tarefa";

		if (_tarefa is not null)
		{
			TituloTarefa = _tarefa.Titulo;
			Descricao = _tarefa.Descricao;
			DataLimite = _tarefa.DataLimite;
			Concluida = _tarefa.Concluida;
			CategoriaSelecionada = Categorias.FirstOrDefault(c => c.Id == _tarefa.CategoriaId);
			foreach (var opcao in Prioridades)
				opcao.Selecionada = opcao.Prioridade.Id == _tarefa.PrioridadeId;
		}
		else
		{
			CategoriaSelecionada = Categorias.FirstOrDefault(c => c.Ativa) ?? Categorias.FirstOrDefault();
			var padrao = Prioridades.FirstOrDefault(o => o.Prioridade.Nome == "Média") ?? Prioridades.LastOrDefault();
			if (padrao is not null)
				padrao.Selecionada = true;
		}
	}

	private string ValidarTitulo()
	{
		if (string.IsNullOrWhiteSpace(TituloTarefa))
			return "Informe um título.";
		if (TituloTarefa.Trim().Length < 3)
			return "O título precisa de ao menos 3 caracteres.";
		return string.Empty;
	}

	[RelayCommand]
	private async Task SalvarAsync()
	{
		ErroTitulo = ValidarTitulo();
		ErroCategoria = CategoriaSelecionada is null ? "Selecione uma categoria." : string.Empty;
		ErroPrioridade = Prioridades.All(o => !o.Selecionada) ? "Selecione uma prioridade." : string.Empty;

		if (ErroTitulo.Length + ErroCategoria.Length + ErroPrioridade.Length > 0)
		{
			await ExibirToastAsync("Corrija os campos destacados.");
			return;
		}

		var tarefa = _tarefa ?? new Tarefa { CriadoEm = DateTime.Now };
		tarefa.Titulo = TituloTarefa.Trim();
		tarefa.Descricao = string.IsNullOrWhiteSpace(Descricao) ? null : Descricao.Trim();
		tarefa.DataLimite = DataLimite;
		tarefa.Concluida = Concluida;
		tarefa.CategoriaId = CategoriaSelecionada!.Id;
		tarefa.PrioridadeId = Prioridades.First(o => o.Selecionada).Prioridade.Id;

		await _banco.SalvarTarefaAsync(tarefa);
		await ExibirToastAsync(_tarefa is null ? "Tarefa criada." : "Tarefa atualizada.");
		await Shell.Current.GoToAsync("..");
	}

	[RelayCommand]
	private Task CancelarAsync() => Shell.Current.GoToAsync("..");
}
