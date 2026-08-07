using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contas.AppCore.ViewModels;
using Contas.AppCore.Views; 

namespace Contas.AppCore.Controles.Sample;

public partial class PopupStackSample : BaseView
{
    public PopupStackSample()
    {
        InitializeComponent();
    }
}

public partial class PopupStackSampleViewModel : BaseViewModel
{
    [ObservableProperty]
    string status;

    public PopupStackSampleViewModel()
    {
        Status = "Pronto";
    }

    [RelayCommand]
    async Task IniciarProcesso()
    {
        try
        {
            var popup = new LoadingPage("Processando...");
            await popup.Show();
            await Task.Delay(15000);
            await popup.Close();
            await AppPopupPage.ShowSucesso("", "Processo concluído");
        }
        catch (Exception ex) 
        {
        }
    }

    [RelayCommand]
    async Task AbrirPopup()
    {
         
    }
}
