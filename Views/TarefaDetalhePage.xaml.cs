using AgendaTarefas.ViewModels;

namespace AgendaTarefas.Views;

public partial class TarefaDetalhePage : ContentPage
{
	private readonly TarefaDetalheViewModel _viewModel;

	public TarefaDetalhePage(TarefaDetalheViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.GarantirCarregadoAsync();
	}
}
