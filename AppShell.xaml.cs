using AgendaTarefas.Views;

namespace AgendaTarefas;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute("tarefaform", typeof(TarefaFormPage));
		Routing.RegisterRoute("tarefadetalhe", typeof(TarefaDetalhePage));
		Routing.RegisterRoute("categoriaform", typeof(CategoriaFormPage));
		Routing.RegisterRoute("prioridadeform", typeof(PrioridadeFormPage));
	}
}
