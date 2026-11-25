using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AgendaTarefas.ViewModels;

public abstract partial class BaseViewModel : ObservableObject
{
	[ObservableProperty]
	private string tituloPagina = string.Empty;

	[ObservableProperty]
	private bool ocupado;

	protected static Task ExibirToastAsync(string mensagem) =>
		Toast.Make(mensagem, ToastDuration.Short).Show();

	protected static Task ExibirSnackbarAsync(string mensagem) =>
		Snackbar.Make(mensagem).Show();

	protected static Task<bool> ConfirmarAsync(string titulo, string mensagem) =>
		Shell.Current.DisplayAlert(titulo, mensagem, "Sim", "Não");

	protected static Task ExibirAvisoAsync(string titulo, string mensagem) =>
		Shell.Current.DisplayAlert(titulo, mensagem, "OK");
}
