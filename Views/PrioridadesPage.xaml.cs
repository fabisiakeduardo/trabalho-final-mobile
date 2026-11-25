using AgendaTarefas.ViewModels;

namespace AgendaTarefas.Views;

public partial class PrioridadesPage : ContentPage
{
	private readonly PrioridadesViewModel _viewModel;

	public PrioridadesPage(PrioridadesViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.CarregarAsync();
	}
}
