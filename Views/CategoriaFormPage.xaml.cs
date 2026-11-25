using AgendaTarefas.ViewModels;

namespace AgendaTarefas.Views;

public partial class CategoriaFormPage : ContentPage
{
	private readonly CategoriaFormViewModel _viewModel;

	public CategoriaFormPage(CategoriaFormViewModel viewModel)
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
