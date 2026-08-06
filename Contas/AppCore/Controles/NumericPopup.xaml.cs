namespace Contas.AppCore.Controles;

public partial class NumericPopup : Mopups.Pages.PopupPage
{
    TaskCompletionSource<decimal?> _taskCompletionSource;
    public NumericPopup(string titulo, string mensagem, decimal valorEstimado = 0)
    {
        InitializeComponent();
        LabelDefaultTitulo.Text = titulo;
        LabelDefaultMensagem.Text = mensagem;
        EntryNumerico.Text = valorEstimado.ToString("F2");
        _taskCompletionSource = new TaskCompletionSource<decimal?>();
        BackgroundColor = Color.FromRgba(0, 0, 0, 190);

    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        NavigationPage.SetHasNavigationBar(this, false);
    }

    public static async Task<decimal?> ColeteDecimal(string titulo, string mensagem, decimal valorEstimado = 0)
    {
        var popup = new NumericPopup(titulo, mensagem, valorEstimado);
        await Mopups.Services.MopupService.Instance.PushAsync(popup);
        return await popup._taskCompletionSource.Task;
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        await Mopups.Services.MopupService.Instance.PopAsync();
        _taskCompletionSource.SetResult(null);
    }

    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        if (decimal.TryParse(EntryNumerico.Text, out decimal valorConvertido))
        {
            _taskCompletionSource.SetResult(valorConvertido);
            await Mopups.Services.MopupService.Instance.PopAsync();

        }
        else
        {
            BorderEntry.Stroke = Color.FromArgb("#7a2101");
        }
    }
}