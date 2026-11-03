using CommunityToolkit.Mvvm.ComponentModel;
using Contas.AppCore.Attributes;
using Contas.AppCore.Controles; 
using Contas.AppCore.Views;
using Core.Interfaces.Repository;
using Core.Interfaces.Services;

namespace Contas.AppCore.ViewModels
{
    public partial class SplashScreenVewModel : BaseViewModel
    {
        [ObservableProperty]
        string descricao;

        [ObservableProperty]
        string versao;

        //[Dependent]
        IDBManager _bancoRepository { get; set; }

        public async Task  CarregueAplicacao()
        {
            try
            {
                _bancoRepository = App.ServiceProvider.GetRequiredService<IDBManager>();
                var versaoDoBanco = _bancoRepository.ObtenhaVersao();
                Versao = versaoDoBanco;
                await _bancoRepository.CarregueMigrationAsync();
                await Task.Delay(2000);

                var menuPage = new MenuPage();
                App.Current.MainPage = new NavigationPage(menuPage);

                //var resumoPage = new ResumoPage();
                //App.Current.MainPage = new NavigationPage(resumoPage);
                //var dindable = resumoPage.BindingContext as ResumoViewModel;
                //await dindable.CarregueContasDoMes();
            }
            catch (Exception e)
            {
                await AppPopupPage.ShowErro("Atenção", e.Message);
            }
        } 
    }
}
