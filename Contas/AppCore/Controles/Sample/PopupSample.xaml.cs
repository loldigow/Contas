using CommunityToolkit.Mvvm.Input;
using Contas.AppCore.ViewModels;
using Contas.AppCore.Views;
using Mopups.Pages;

namespace Contas.AppCore.Controles.Sample;

public partial class PopupSample : BaseView
{
	public PopupSample()
	{
		InitializeComponent();
	} 
}

public partial class PopupSampleViewModel : BaseViewModel
{
    [RelayCommand]
    async void Sucesso()
    {
       await AppPopupPage.ShowSucesso("Sucesso", "Mas o amor eu sei que é natural");
    }

    [RelayCommand]
    async void Alerta()
    {
        await AppPopupPage.ShowAlerta("Alerta", "Assasino, nao seja um");
    }

    [RelayCommand]
    async void Erro()
    {
        await AppPopupPage.ShowErro("Erro", "ANd Boom, they just worked well");
    }
}