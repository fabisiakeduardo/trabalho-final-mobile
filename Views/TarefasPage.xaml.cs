using AgendaTarefas.ViewModels;

namespace AgendaTarefas.Views;

public partial class TarefasPage : ContentPage
{
	private readonly TarefasViewModel _viewModel;

	public TarefasPage(TarefasViewModel viewModel)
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

public class TarefasTodasPage : TarefasPage
{
	public TarefasTodasPage(TarefasViewModel viewModel) : base(viewModel)
	{
		viewModel.Modo = "Todas";
	}
}

public class TarefasPendentesPage : TarefasPage
{
	public TarefasPendentesPage(TarefasViewModel viewModel) : base(viewModel)
	{
		viewModel.Modo = "Pendentes";
	}
}

public class TarefasConcluidasPage : TarefasPage
{
	public TarefasConcluidasPage(TarefasViewModel viewModel) : base(viewModel)
	{
		viewModel.Modo = "Concluidas";
	}
}
