using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contas.AppCore.AppEnum;
using Contas.AppCore.Attributes;
using Contas.AppCore.Controles;
using Contas.AppCore.Models;
using Contas.AppCore.Parametros;
using Core.Enumeradores;
using Core.Interfaces.Repository;
using Core.Interfaces.Services;
using Core.Model;
using System.Collections.ObjectModel;

namespace Contas.AppCore.ViewModels
{
    public partial class CadastroLancamentoViewModel : BaseViewModel
    {
        [ObservableProperty]
        string nomeTela;

        [ObservableProperty]
        bool editavel;

        [ObservableProperty]
        bool botaoEditarVisivel;

        [ObservableProperty]
        bool botaoBaixarVisivel;

        [ObservableProperty]
        bool botaoSalvarVisivel;

        [ObservableProperty]
        bool botaoExcluirVisivel;

        [ObservableProperty]
        bool podeMudarTipoDeLancamento;

        [ObservableProperty]
        LancamentoAppModel lancamentoAppModel;

        [ObservableProperty]
        bool baixado;

        [ObservableProperty]
        bool podeParcelar;

        [ObservableProperty]
        int parcelas;

        [ObservableProperty]
        decimal totalParcelas; 

        [ObservableProperty]
        string moedaSimbolo;

        public ObservableCollection<ParcelaAppModel> ParcelaAppModels { get; set; } = new ObservableCollection<ParcelaAppModel>();

        public Array TipoLancamentoItems => Enum.GetValues(typeof(TipoDeContaEnum));

        [Dependent]
        ICadastroLancamentoService _cadastroLancamentoService { get; set; }

        [Dependent]
        IMoedasRepository moedasRepository { get; set; }


        public CadastroLancamentoViewModel()
        {
            NomeTela = "Cadastro lançamento";
            DescricaoCancelarVoltar = "Voltar";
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
        void AoTrocarTipoDeConta(object tipoDeContaObject)
        {
            if (tipoDeContaObject is TipoDeContaEnum enumerador)
            {
                PodeParcelar = enumerador == TipoDeContaEnum.Saida && string.IsNullOrEmpty(LancamentoAppModel.ID);
                if (!PodeParcelar)
                {
                    ParcelaAppModels.Clear();
                    Parcelas = 1;
                }
            }
        }
         
        [RelayCommand]
        void AdicioneParcela(string parametro)
        {
            if (parametro == "+")
            {
                Parcelas++;
                ParcelaAppModels.Add(new ParcelaAppModel()
                {
                    Data = LancamentoAppModel.Data.AddMonths(Parcelas - 1),
                    ValorParcela = LancamentoAppModel.Valor,
                    Parcela = Parcelas
                });
            }
            else if (ParcelaAppModels.Count > 1)
            {
                Parcelas--;
                ParcelaAppModels.RemoveAt(ParcelaAppModels.Count - 1);
            }
            TotalParcelas = LancamentoAppModel.Valor + ParcelaAppModels.Sum(X => X.ValorParcela);
        }




        public override async Task OnAppearingAsync(object parametro)
        {
            await Task.Run(async () =>
            {
                if (parametro is Lancamento lancamento)
                {
                    LancamentoAppModel = new LancamentoAppModel(lancamento);
                    NomeTela = lancamento.Nome;
                    BotaoExcluirVisivel = true;
                    BotaoEditarVisivel = !lancamento.Baixado;
                    BotaoSalvarVisivel = false;
                    PodeMudarTipoDeLancamento = false;
                    Baixado = lancamento.Baixado && lancamento.TipoLancamento == TipoDeContaEnum.Saida;
                    BotaoBaixarVisivel = lancamento.TipoLancamento == TipoDeContaEnum.Saida && !lancamento.Baixado;
                    Editavel = false;

                    var moeda = await moedasRepository.GetMoedaAsync(lancamento?.MoedaID);
                    MoedaSimbolo = moeda.Simbolo;

                }

                if (parametro is CadastroLancamentoParametro cadastroLancamentoParametro)
                {
                    MoedaSimbolo = cadastroLancamentoParametro.Moeda.Simbolo;
                    PodeParcelar = false;
                    BotaoExcluirVisivel = false;
                    BotaoEditarVisivel = false;
                    BotaoSalvarVisivel = true;
                    BotaoBaixarVisivel = false;
                    Editavel = true;
                    PodeMudarTipoDeLancamento = true;
                    Baixado = false;

                    LancamentoAppModel = new LancamentoAppModel()
                    {
                        Data = cadastroLancamentoParametro.DataRecomendada,
                        Valor = 0,
                        MoedaId = cadastroLancamentoParametro.Moeda.ID,
                    };
                    //Nao colocar dentro do contrutor de LancamentoAppModel;
                    LancamentoAppModel.OnDateChanged = new Command((parametro) =>
                    {
                        if (parametro is DateTime data)
                        {
                            foreach (var parcela in ParcelaAppModels)
                            {
                                parcela.Data = data.AddMonths(parcela.Parcela - 1);
                            }
                        }
                    });
                }
            });
        }

        [RelayCommand]
        async Task Baixe()
        {
            try
            {
                var opcaoDeEdicao = await PopupSelection.Select<SimNaoEnum>("Confirmar", "Deseja Dar baixa no lancamento");
                var valorBaixa = await NumericPopup.ColeteDecimal("Baixa de lançamento", "Digite o valor total da baixa, este valor nao altera o valor da conta", LancamentoAppModel.Valor);
                if (opcaoDeEdicao == SimNaoEnum.SIM && valorBaixa != null)
                {
                    var lancamento = new Lancamento()
                    {
                        ID = LancamentoAppModel.ID,
                        Baixado = true,
                        ValorBaixa = valorBaixa.Value
                    };
                    
                    await _cadastroLancamentoService.BaixeLancamento(lancamento);
                    Baixado = true;

                    await AppPopupPage.ShowSucesso("Sucesso", "Baixa realizada");
                    LancamentoAppModel.ValorBaixa = valorBaixa.Value;

                    BotaoBaixarVisivel = false;
                    BotaoEditarVisivel = false;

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
            var loadingPopup = new LoadingPage();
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

                await loadingPopup.Show();

                if (ParcelaAppModels.Any())
                {
                    int contador = 1;
                    var listaDeLancamentos = new List<Lancamento>
                    {
                        new Lancamento()
                        {
                            Nome = $"{LancamentoAppModel.Nome} ({contador}/{ParcelaAppModels.Count + 1})",
                            Descricao = LancamentoAppModel.Observacao,
                            Valor = LancamentoAppModel.Valor,
                            Data = LancamentoAppModel.Data,
                            TipoLancamento = LancamentoAppModel.TipoLancamento,
                            Baixado = false,
                            MoedaID = LancamentoAppModel.MoedaId
                        }
                    };

                    foreach (var parcela in ParcelaAppModels)
                    {
                        listaDeLancamentos.Add(new Lancamento()
                        {
                            Nome = $"{LancamentoAppModel.Nome} ({++contador}/{ParcelaAppModels.Count + 1})",
                            Descricao = LancamentoAppModel.Observacao,
                            Valor = parcela.ValorParcela,
                            Data = parcela.Data,
                            TipoLancamento = LancamentoAppModel.TipoLancamento,
                            Baixado = false,
                            MoedaID = LancamentoAppModel.MoedaId
                        });
                    }

                    if (await _cadastroLancamentoService.SalveAsync(listaDeLancamentos) == contador)
                    {
                        await AppPopupPage.ShowSucesso("Sucesso", "Lançamentos salvo com sucesso");
                        var lancamento = listaDeLancamentos.FirstOrDefault();
                        LancamentoAppModel.ID = lancamento.ID;
                        LancamentoAppModel.Lancamento = lancamento;
                        PodeParcelar = false;
                        ParcelaAppModels.Clear();
                    }
                }
                else
                {
                    var lancamento = new Lancamento()
                    {
                        ID = LancamentoAppModel.ID,
                        Nome = LancamentoAppModel.Nome,
                        Descricao = LancamentoAppModel.Observacao,
                        Valor = LancamentoAppModel.Valor,
                        Data = LancamentoAppModel.Data,
                        TipoLancamento = LancamentoAppModel.TipoLancamento,
                        Baixado = false,
                        MoedaID = LancamentoAppModel.MoedaId
                    };

                    if (!string.IsNullOrEmpty(LancamentoAppModel.Lancamento?.CommandoID))
                    {

                        lancamento.CommandoID = LancamentoAppModel.Lancamento.CommandoID;
                    }

                    if (await _cadastroLancamentoService.SalveAsync(lancamento) == 1)
                    {
                        await AppPopupPage.ShowSucesso("Sucesso", "Lançamento salvo com sucesso");
                    }

                    LancamentoAppModel.ID = lancamento.ID;
                    BotaoBaixarVisivel = !lancamento.Baixado;
                }
                BotaoExcluirVisivel = true;
                BotaoEditarVisivel = true;
                BotaoSalvarVisivel = false;
                Editavel = false;
                DescricaoCancelarVoltar = "Voltar";

            }
            catch (Exception ex)
            {
                await AppPopupPage.ShowErro("Erro", ex.Message);
            }
            finally
            {
                await loadingPopup.Close();
            }
        }

        private async Task<bool> ModelEhValido()
        {
            if (string.IsNullOrEmpty(LancamentoAppModel.Nome))
            {
                await AppPopupPage.ShowAlerta("Atenção", "Nome nao pode estar vazio");
                return false;
            }

            if (string.IsNullOrEmpty(LancamentoAppModel.Observacao))
            {
                await AppPopupPage.ShowAlerta("Atenção", "Observação nao pode estar vazio");
                return false;
            }
            return true;
        }

        [RelayCommand]
        async Task Volte()
        {
            if (DescricaoCancelarVoltar == "Cancelar")
            {
                //PodeEditar = !PodeEditar;
                DescricaoCancelarVoltar = "Voltar";
                return;
            }
            await Page.Navigation.PopAsync();
        }

        [RelayCommand]
        async Task HabiliteEdicao()
        {
            BotaoExcluirVisivel = false;
            BotaoEditarVisivel = false;
            BotaoSalvarVisivel = true;
            BotaoBaixarVisivel = false;
            Editavel = true;
            DescricaoCancelarVoltar = "Cancelar";
        }

        [RelayCommand]
        async Task Exclua()
        {
            var desejaExluir = await PopupSelection.Select<SimNaoEnum>("Confirmar", "Deseja realmente excluir este lançamento") ?? SimNaoEnum.NAO;

            if (desejaExluir == SimNaoEnum.NAO)
            {
                return;
            }

            OpcaoExlusaoEnum formaExclusao = OpcaoExlusaoEnum.EXCLUIRREGISTRO;
            if (!string.IsNullOrEmpty(LancamentoAppModel.Lancamento.CommandoID))
            {
                formaExclusao = await PopupSelection.Select<OpcaoExlusaoEnum>("Confirmar", "Este lançamento faz parte de uma série de lançamentos. \r\nDeseja apagar somente este lançamento ou a série inteira? \r\nLançamentos baixados não serão excluidos.") ?? OpcaoExlusaoEnum.EXCLUIRREGISTRO;
            }

            if (formaExclusao == OpcaoExlusaoEnum.EXCLUIRREGISTRO)
            {
                await _cadastroLancamentoService.ExcluaLancamento(LancamentoAppModel.ID);
                await AppPopupPage.ShowSucesso("Sucesso", "Lançamento excluido com sucesso");
            }

            if (formaExclusao == OpcaoExlusaoEnum.EXCLUIRSERIE)
            {
                await _cadastroLancamentoService.ExcluaSerieDeLancamentos(LancamentoAppModel.Lancamento.CommandoID);
                await AppPopupPage.ShowSucesso("Sucesso", "Lançamentos excluidos com sucesso");
            }


            await Page.Navigation.PopAsync();
        }
    }
}
