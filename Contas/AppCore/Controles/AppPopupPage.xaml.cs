using Mopups.Services;

namespace Contas.AppCore.Controles;

public partial class AppPopupPage : BasePopup
{
    public TaskCompletionSource task;
	public AppPopupPage(string titulo, string mensagem, TipoPopup tipoDePopup)
	{
		InitializeComponent();
        PainelDeSucessoTitulo.Text = titulo;
        PainelDeSucessoMensagem.Text = mensagem;
        BackgroundColor = Color.FromRgba(0, 0, 0, 150);
        task = new TaskCompletionSource();

        switch (tipoDePopup)
		{
			case TipoPopup.Sucesso:
                Botao.BackgroundColor = Color.FromArgb("#46c6b0");
				break;

            case TipoPopup.Alerta: 
                Botao.BackgroundColor = Color.FromArgb("#fcc62a");
                break;

            default:
                Botao.BackgroundColor = Color.FromArgb("#7a2101");
                break;
        }

	}

	public static async  Task ShowAlerta(string titulo, string descricao)
	{
		var popup = new AppPopupPage(titulo, descricao, TipoPopup.Alerta);
		await MopupService.Instance.PushAsync(popup);
        await popup.task.Task;
    }
    public static async Task ShowSucesso(string titulo, string descricao)
	{ 
		var popup = new AppPopupPage(titulo, descricao, TipoPopup.Sucesso);
		await MopupService.Instance.PushAsync(popup);
        await popup.task.Task;
    }
    public static async  Task ShowErro(string titulo, string descricao)
	{
		var popup = new AppPopupPage(titulo, descricao, TipoPopup.Erro);
		await MopupService.Instance.PushAsync(popup);
        await popup.task.Task;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        NavigationPage.SetHasNavigationBar(this, false);
    }


    private async void Botao_Clicked(object sender, EventArgs e)
    {
        await MopupService.Instance.PopAsync();
        task.SetResult();
    }
}


public enum TipoPopup
{
    Sucesso = 0,
    Alerta = 1,
    Erro = 2
}