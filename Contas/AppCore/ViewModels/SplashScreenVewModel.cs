using CommunityToolkit.Mvvm.ComponentModel;
using Contas.AppCore.Attributes;
using Contas.AppCore.Controles.Sample;
using Contas.AppCore.Views;
using Core.Interfaces.Repository;

namespace Contas.AppCore.ViewModels
{
    public partial class SplashScreenVewModel : BaseViewModel
    {
        [ObservableProperty]
        string descricao;

        [ObservableProperty]
        string versao;

        [Dependent]
        IBancoRepository _bancoRepository { get; set; }

        public override async Task OnAppearingAsync(object parametros)
        {
            var versaoDoBanco = _bancoRepository.ObtenhaVersao();
            Versao = versaoDoBanco;
            await _bancoRepository.CarregueMigrationAsync();
            await Task.Delay(2000);
            App.Current.MainPage = new NavigationPage(new ResumoPage());
        }
    }
}
