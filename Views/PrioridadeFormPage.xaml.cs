using AgendaTarefas.ViewModels;

namespace AgendaTarefas.Views;

public partial class PrioridadeFormPage : ContentPage
{
	private readonly PrioridadeFormViewModel _viewModel;

	public PrioridadeFormPage(PrioridadeFormViewModel viewModel)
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
