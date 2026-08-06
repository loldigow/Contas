using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contas.AppCore.Attributes;
using Contas.AppCore.Controles;
using Contas.AppCore.Models;
using Core.Enumeradores;
using Core.Interfaces.Services;
using Core.Model;

namespace Contas.AppCore.ViewModels
{
    public partial class CadastroLancamentoViewModel : BaseViewModel
    {
        [ObservableProperty]
        string nomeTela;

        [ObservableProperty]
        bool ehTelaEditavel;

        [ObservableProperty]
        bool ehBaixavel;

        [ObservableProperty]
        LancamentoAppModel lancamentoAppModel;

        public Array TipoLancamentoItems => Enum.GetValues(typeof(TipoDeContaEnum));

        [Dependent]
        ICadastroLancamentoService _cadastroLancamentoService { get; set; }


        public CadastroLancamentoViewModel()
        {
            NomeTela = "Cadastro lançamento";
            DescricaoCancelarVoltar = "Voltar";
            EhTelaEditavel = false;
            EhBaixavel = false;
        }

        [ObservableProperty]
        string descricaoCancelarVoltar;

        public Func<object, Task<List<object>>> FiltraTipoDeConta => async (filtros) =>
        {
            var elementos = new List<TipoDeContaEnum>()
            {
                TipoDeContaEnum.Entrada,
                TipoDeContaEnum.Saida
            };

            if (filtros is string descricaoTexto)
            {
                if (!string.IsNullOrEmpty(descricaoTexto))
                {
                    elementos = elementos.Where(x => x.ToString().Contains(descricaoTexto, StringComparison.OrdinalIgnoreCase)).ToList();
                }
            }

            return elementos.Cast<object>().ToList();
        };

        [RelayCommand]
        async void AoTrocarTipoDeConta(object tipoDeContaObject)
        {
            //if (tipoDeContaObject is TipoDeContaEnum enumerador)
            //{
            //    PodeParcelar = enumerador == TipoDeContaEnum.Despesa && EstaEditando;
            //}
            //else
            //{
            //    PodeParcelar = false;
            //}
        }


        public override async Task OnAppearingAsync(object parametro)
        {
            await Task.Run(async () =>
            {
                if (parametro is Lancamento lancamento)
                {
                    LancamentoAppModel = new LancamentoAppModel(lancamento);
                    NomeTela = lancamento.Nome;
                    EhTelaEditavel = false; ;
                    EhBaixavel = !lancamento.Baixado; ;
                }
                else
                {
                    EhTelaEditavel = true;
                    LancamentoAppModel = new LancamentoAppModel()
                    {
                        Data = DateTime.Now,
                        Valor = 0
                    };
                }
            });
        }

        [RelayCommand]
        async Task Baixe()
        {
            var opcaoDeEdicao = await PopupSelection.Select<SimNaoEnum>("Confirmar", "Deseja Dar baixa no lancamento");
            var valorBaixa = await NumericPopup.ColeteDecimal("Baixa de lançamento", "Digite o valor total da baixa, este valor nao altera o valor da conta", LancamentoAppModel.Valor);
            if(opcaoDeEdicao == SimNaoEnum.SIM && valorBaixa != null)
            {

            }
            
            try
            {
                if(opcaoDeEdicao == SimNaoEnum.SIM)
                {

                    var lancamento = new Lancamento()
                    {
                        ID = LancamentoAppModel.ID
                    };
                    //await _cadastroLancamentoService.BaixeLancamento();
                }
            }
            catch (Exception e)
            {
                await AppPopupPage.ShowErro("Erro", e.Message);
            }
        }

        [RelayCommand]
        async Task Salve()
        {
            try
            {
                var opcaoDeEdicao = await PopupSelection.Select<SimNaoEnum>("Confirmar", "Deseja salvar o lançamento") ?? SimNaoEnum.NAO;

                if (opcaoDeEdicao == SimNaoEnum.NAO)
                {
                    return;
                }

                var modelValido = await ModelEhValido();
                if (!modelValido)
                {
                    return;
                }

                var lancamento = new Lancamento()
                {
                    ID = LancamentoAppModel.ID,
                    Nome = LancamentoAppModel.Nome,
                    Descricao = LancamentoAppModel.Observacao,
                    Valor = LancamentoAppModel.Valor,
                    Data = LancamentoAppModel.Data,
                    TipoLancamento = LancamentoAppModel.TipoLancamento,
                    Baixado = false
                };

                if (await _cadastroLancamentoService.SalveAsync(lancamento) == 1)
                {
                    await AppPopupPage.ShowSucesso("Sucesso", "Lançamento salvo com sucesso");
                }

            }
            catch (Exception ex)
            {
                await AppPopupPage.ShowErro("Erro", ex.Message);
            }
        }

        private async Task<bool> ModelEhValido()
        {
            if (string.IsNullOrEmpty(LancamentoAppModel.Nome))
            {
                await AppPopupPage.ShowAlerta("Atenção", "Nome nao pode estar vazio");
                return false;
            }
            return true;
        }

        [RelayCommand]
        async Task Volte()
        {
            if (DescricaoCancelarVoltar == "Cancelar")
            {
                EhTelaEditavel = !EhTelaEditavel;
                DescricaoCancelarVoltar = "Voltar";
                return;
            }
            Page.Navigation.PopAsync();
        }

        [RelayCommand]
        async Task HabiliteEdicao()
        {
            EhTelaEditavel = !EhTelaEditavel;
            DescricaoCancelarVoltar = "Cancelar";
        }
    }
}
