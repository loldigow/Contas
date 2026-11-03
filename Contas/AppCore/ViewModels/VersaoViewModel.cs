using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contas.AppCore.Attributes;
using Core.Interfaces.Repository;
using Core.Interfaces.Services;

namespace Contas.AppCore.ViewModels
{
    public partial class VersaoViewModel : BaseViewModel
    {
        [ObservableProperty]
        string versaoAPP;

        [ObservableProperty]
        string versaoBanco;

        [Dependent]
        IDBManager _bancoRepository { get; set; }


        public override async Task OnAppearingAsync(object parametro)
        {
            VersaoAPP = AppInfo.Current.VersionString;
            VersaoBanco = _bancoRepository.ObtenhaVersao();
            await base.OnAppearingAsync(parametro);
        }

        [RelayCommand]
        async void Voltar()
        {
            await Page.Navigation.PopAsync();
        }
         
    }
}
