using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contas.AppCore.Attributes;
using Contas.AppCore.Controles;
using Contas.AppCore.Models;
using Contas.AppCore.Views;
using Core.Interfaces.Repository;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Contas.AppCore.ViewModels
{
    public partial class MenuPageViewModel : BaseViewModel
    {
        public ObservableCollection<MoedaCardModel> MoedasCards { get; set; } = new ObservableCollection<MoedaCardModel>();
        public ObservableCollection<ProximosLancamentosAppModel> ProximosLancamentosCards { get; set; } = new ObservableCollection<ProximosLancamentosAppModel>();

        [ObservableProperty]
        PerfilAppModel perfilModel;

        [Dependent]
        public IMoedasRepository _moedaRepository { get; set; }

        [Dependent]
        public IProximosLancamentosRepository _proximosLancamentosRepository { get; set; }

        [Dependent]
        public IPerfilRepository _perfilRepository { get; set; }


        public override async Task OnAppearingAsync(object parametro)
        {
            await CarreguePerfil();
            await CarregueMoedas();
            await CarregueProximos30Lancamentos();
        }

        private async Task CarregueProximos30Lancamentos()
        {
            try
            {

                ProximosLancamentosCards.Clear();
                var lancamentos = await _proximosLancamentosRepository.ObtenhaProximosLancamentos();
                foreach (var lancamento in lancamentos.OrderBy(x => x.DataLancamento))
                {
                    ProximosLancamentosCards.Add(new ProximosLancamentosAppModel()
                    {
                        DataLancamento = lancamento.DataLancamento,
                        Valor = lancamento.Valor ,
                        Simbolo = lancamento.Simbolo ,
                        Nome = lancamento.Nome,
                        IdLancamento = lancamento.Id,
                        CorLancamento = Color.FromRgba(lancamento.TipoDeConta == Core.Enumeradores.TipoDeContaEnum.Entrada ? "#10b64a" : "#e33c2f"),
                    });
                }
            }
            catch (Exception e)
            {
                await AppPopupPage.ShowErro("Erro", e.Message);
            }
        }

        private async Task CarregueMoedas()
        {
            MoedasCards.Clear();
            var MoedasCadastradas = await _moedaRepository.GetMoedas();
            foreach (var moeda in MoedasCadastradas)
            {
                MoedasCards.Add(new MoedaCardModel()
                {
                    Simbolo = moeda.Simbolo,
                    Nome = moeda.Name,
                    OnTap = new Command(async () =>
                    {
                        await AbraResumoMoeda(moeda);
                    })
                });
            }

            MoedasCards.Add(new MoedaCardModel()
            {
                CadastroCard = true,
                OnTap = new Command(async () =>
                {
                    await CadastroMoeda();
                })
            });
        } 

        private async Task AbraResumoMoeda(Moeda moeda)
        {
            var ResumeViewModel = new ResumoViewModel()
            {
                Moeda = MoedaAppModel.FromMoeda(moeda)
            };
            var resumoPage = new ResumoPage()
            {
                BindingContext = ResumeViewModel
            };
            resumoPage.PageClosed += async (sender, e) =>
            {
                await CarregueProximos30Lancamentos();
            };
            await ResumeViewModel.CarregueContasDoMes();
            await Page.Navigation.PushAsync(resumoPage);
        }

        [RelayCommand]
        async Task CadastroMoeda()
        {
            var page = new CadastroMoeda();
            page.PageClosed += async (sender, e) =>
            {
                await CarregueMoedas();
            };
            await Page.Navigation.PushAsync(page);
        }

        [RelayCommand]
        async Task Configuracoes()
        {

        }

        [RelayCommand]
        async Task Perfil()
        {
            var page = new CadastroPerfilPage();
            page.PageClosed += async (sender, e) =>
            {
                await CarreguePerfil();
            };
            await Page.Navigation.PushAsync(page);
        }

        private async Task CarreguePerfil()
        {
            var perfil = await _perfilRepository.GetPerfil();
            PerfilModel = new PerfilAppModel()
            {
                NomeUsuario = perfil?.Nome
            };
        }

        [RelayCommand]
        async Task Versao()
        {

        }
    }
}
