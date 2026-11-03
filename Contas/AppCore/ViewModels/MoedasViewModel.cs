using CommunityToolkit.Mvvm.Input;
using Contas.AppCore.Attributes;
using Contas.AppCore.Controles;
using Contas.AppCore.Models;
using Contas.AppCore.Views;
using Core.Enumeradores;
using Core.Interfaces.Repository;
using Core.Interfaces.Services;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Contas.AppCore.ViewModels
{
    internal partial class MoedasViewModel : BaseViewModel
    {
        public ObservableCollection<GestaoMoedaCardModel> Moedas { get; set; } = new ObservableCollection<GestaoMoedaCardModel>();

        [Dependent]
        IMoedaService _moedasService { get; set; }
        [Dependent]
        IMoedasRepository _moedasRepository { get; set; }

        public override async Task OnAppearingAsync(object parametro)
        {
            await CarregueMoedas();
        }

        private async Task CarregueMoedas()
        {
            try
            {
                Moedas.Clear();
                var moedasInfo = await _moedasRepository.GetMoedasInfoAsync();
                foreach (var moeda in moedasInfo)
                {
                    Moedas.Add(GestaoMoedaCardModel.FromMoedaInfoDTO(moeda));
                }
            }
            catch (Exception e)
            {
                await AppPopupPage.ShowErro("Erro", e.Message);
            }
        }

        [RelayCommand]
        async Task ApagueMoeda(GestaoMoedaCardModel moeda)
        {
            var result = await PopupSelection.Select<SimNaoEnum>("Confirmar", $"Deseja apagar '{moeda.Name}'\r\nAo apagar esta moeda, todos os lançamentos serão excluidos e inclusive as baixas") ?? SimNaoEnum.NAO;
            if (result == SimNaoEnum.SIM)
            {
                try
                {
                    if (await _moedasService.ApagueMoedaAsync(moeda.IDMoeda))
                    {
                        await AppPopupPage.ShowSucesso("Sucesso", "Moeda excluída com sucesso");
                    }
                }
                catch (Exception e)
                {
                    await AppPopupPage.ShowErro("Erro", e.Message);
                }
            }
        }

        [RelayCommand]
        async Task Voltar()
        {
            await Page.Navigation.PopAsync();
        }

        [RelayCommand]
        async Task AbraCadastroMoeda()
        {
            var page = new CadastroMoeda();
            page.PageClosed += async (sender, e) =>
            {
                await CarregueMoedas();
            };
            await Page.Navigation.PushAsync(page);
        }
    }
}
