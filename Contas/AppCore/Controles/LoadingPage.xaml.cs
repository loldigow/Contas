using Mopups.Services;
using Microsoft.Maui.ApplicationModel;
using System.Threading;
using System.Threading.Tasks;

namespace Contas.AppCore.Controles;

public partial class LoadingPage : BasePopup
{
    CancellationTokenSource cts = new CancellationTokenSource();
    public LoadingPage(string mensagem = "Carregando")
    {
        InitializeComponent();
        BackgroundColor = Color.FromRgba(0, 0, 0, 150);
        MensagemLabel.Text = mensagem;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        cts = new CancellationTokenSource();
        NavigationPage.SetHasNavigationBar(this, false);
        Task.Run(async () =>
        {
            while (!cts.IsCancellationRequested)
            {
                Icon.Rotation = 0;
                await Icon.RotateToAsync(360, 1000, Easing.Linear);
            }
        });
    }

    public async Task Close()
    {
        // cancel the animation loop before closing
        cts?.Cancel();
        await base.Close();
    }
}