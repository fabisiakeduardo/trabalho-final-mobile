using AgendaTarefas.Data;
using AgendaTarefas.ViewModels;
using AgendaTarefas.Views;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace AgendaTarefas;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<AgendaDatabase>();

		builder.Services.AddTransient<DashboardViewModel>();
		builder.Services.AddTransient<TarefasViewModel>();
		builder.Services.AddTransient<TarefaFormViewModel>();
		builder.Services.AddTransient<TarefaDetalheViewModel>();
		builder.Services.AddTransient<CategoriasViewModel>();
		builder.Services.AddTransient<CategoriaFormViewModel>();
		builder.Services.AddTransient<PrioridadesViewModel>();
		builder.Services.AddTransient<PrioridadeFormViewModel>();
		builder.Services.AddTransient<SobreViewModel>();

		builder.Services.AddTransient<DashboardPage>();
		builder.Services.AddTransient<TarefasTodasPage>();
		builder.Services.AddTransient<TarefasPendentesPage>();
		builder.Services.AddTransient<TarefasConcluidasPage>();
		builder.Services.AddTransient<TarefaFormPage>();
		builder.Services.AddTransient<TarefaDetalhePage>();
		builder.Services.AddTransient<CategoriasPage>();
		builder.Services.AddTransient<CategoriaFormPage>();
		builder.Services.AddTransient<PrioridadesPage>();
		builder.Services.AddTransient<PrioridadeFormPage>();
		builder.Services.AddTransient<SobrePage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
