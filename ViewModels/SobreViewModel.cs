using AgendaTarefas.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AgendaTarefas.ViewModels;

public partial class SobreViewModel : BaseViewModel
{
	private readonly AgendaDatabase _banco;

	[ObservableProperty]
	private string versao;

	public SobreViewModel(AgendaDatabase banco)
	{
		_banco = banco;
		TituloPagina = "Sobre";
		versao = AppInfo.VersionString;
	}

	[RelayCommand]
	private async Task AdicionarExemplosAsync()
	{
		var adicionadas = await _banco.AdicionarExemplosAsync();
		await ExibirSnackbarAsync(adicionadas > 0
			? $"{adicionadas} tarefa(s) de exemplo adicionadas."
			: "Os dados de exemplo já foram adicionados.");
	}
}
