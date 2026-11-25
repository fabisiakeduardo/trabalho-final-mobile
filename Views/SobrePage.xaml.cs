using AgendaTarefas.ViewModels;

namespace AgendaTarefas.Views;

public partial class SobrePage : ContentPage
{
	public SobrePage(SobreViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
