using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contas.AppCore.Attributes;
using Contas.AppCore.Controles;
using Contas.AppCore.Models;
using Core.Enumeradores;
using Core.Interfaces.Repository;
using Core.Models;

namespace Contas.AppCore.ViewModels
{
    public partial class CadastroMoedaViewModel : BaseViewModel
    {
        [Dependent]
        public IMoedasRepository _moedaRepository { get; set; }

        [ObservableProperty]
        MoedaAppModel moedaAppModel;

        [ObservableProperty]
        bool salvarIsVisible;

        public CadastroMoedaViewModel()
        {
            SalvarIsVisible = true;
            MoedaAppModel = new MoedaAppModel();
        }

        [RelayCommand]
        async void Voltar()
        {
            await Page.Navigation.PopAsync();
        }

        [RelayCommand]
        async Task Salvar()
        {
            var opcaoDeEdicao = await PopupSelection.Select<SimNaoEnum>("Confirmar", "Deseja salvar a moeda?");
            var loadingPopup = new LoadingPage();
            try
            {
                await loadingPopup.Show();
                if (opcaoDeEdicao == SimNaoEnum.SIM)
                {
                    var moedaModel = new Moeda()
                    {
                        ID = MoedaAppModel.ID,
                        Simbolo = MoedaAppModel.Simbolo,
                        Name = MoedaAppModel.Nome,
                        Sigla = MoedaAppModel.Sigla,

                    };

                    if (await _moedaRepository.Salve(moedaModel) == 1)
                    {
                        await AppPopupPage.ShowSucesso("Sucesso", "Baixa realizada");
                        SalvarIsVisible = false;
                    }
                }
            }
            catch (Exception e)
            {
                await AppPopupPage.ShowErro("Erro", e.Message);
            }
            finally
            {
                await loadingPopup.Close();
            }
        }
    }
}
