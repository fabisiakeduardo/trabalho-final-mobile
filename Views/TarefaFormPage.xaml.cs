using AgendaTarefas.ViewModels;

namespace AgendaTarefas.Views;

public partial class TarefaFormPage : ContentPage
{
	private readonly TarefaFormViewModel _viewModel;

	public TarefaFormPage(TarefaFormViewModel viewModel)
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
