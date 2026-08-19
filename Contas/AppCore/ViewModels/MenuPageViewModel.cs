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

        [Dependent]
        public IMoedasRepository moedaRepository { get; set; }


        public override async Task OnAppearingAsync(object parametro)
        {
            var MoedasCadastradas = await moedaRepository.GetMoedas();
            foreach (var moeda in MoedasCadastradas)
            {
                MoedasCards.Add(new MoedaCardModel()
                {
                    SiglaMoeda = moeda.Sigla,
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
                    await AbraCadastroMoeda();
                })
            });
        }

        private async Task AbraCadastroMoeda()
        {
            var page = new CadastroMoeda(); 
            page.PageClosed += async (sender, e) =>
            {
                if(e.Parametro is Moeda moeda)
                {

                }
            };
            await Page.Navigation.PushAsync(page);
        }

        private async Task AbraResumoMoeda(Moeda moeda)
        {
        }
    }
}
