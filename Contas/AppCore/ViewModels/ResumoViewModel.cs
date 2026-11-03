using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contas.AppCore.Attributes;
using Contas.AppCore.Controles;
using Contas.AppCore.Models;
using Contas.AppCore.Parametros;
using Contas.AppCore.Views;
using Core.Interfaces.Services;
using Core.Services;
using System.Collections.ObjectModel;

namespace Contas.AppCore.ViewModels
{
    public partial class ResumoViewModel : BaseViewModel
    {
        public ObservableCollection<CardSection> Cards { get; set; } = new ObservableCollection<CardSection>();

        [Dependent]
        IRelatorioMesService _relatorioMesService { get; set; }

        public ResumoViewModel()
        {
            Data = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        }

        [ObservableProperty]
        DateTime data;

        [ObservableProperty]
        decimal acumuladoDoUltimoMes;

        [ObservableProperty]
        decimal totalFinalDoMes;

        [ObservableProperty]
        decimal totalEntradasFinalDoMes;

        [ObservableProperty]
        decimal totalSaidasFinalDoMes;

        [ObservableProperty]
        decimal finalDoMes;

        public MoedaAppModel Moeda { get; set; }

        [ObservableProperty]
        bool podeAdicionarContas;

        [ObservableProperty]
        int contas;

        [ObservableProperty]
        bool mesDisponivelParaBaixar;
        [RelayCommand]
        async Task FecharMes()
        {

        }

        [RelayCommand]
        async Task TroqueData(string direcao)
        {
            int numero = direcao == "+" ? 1 : -1;
            Data = Data.AddMonths(numero);

            var loadingPopup = new LoadingPage();
            await loadingPopup.Show();
            await CarregueContasDoMes();
            await loadingPopup.Close(); 
        }

        [RelayCommand]
        async Task Volte()
        {
            await Page.Navigation.PopAsync();
        }

        [RelayCommand]
        async Task AbraConta(object itemSelecionado)
        {
            CadastroLancamentoPage page;
            if (itemSelecionado is DayCard card)
            {
                page = new CadastroLancamentoPage(card.Lancamento);
            }
            else
            {
                page = new CadastroLancamentoPage(new CadastroLancamentoParametro()
                {
                    Moeda = Moeda,
                    DataRecomendada = new DateTime(Data.Year, Data.Month, DateTime.Now.Day)
                });
            }
            page.PageClosed += async (sender, e) =>
            {
                var loadingPopup = new LoadingPage();
                await loadingPopup.Show();
                await CarregueContasDoMes();
                await loadingPopup.Close();
            };
            await Page.Navigation.PushAsync(page);
        }

        public async Task CarregueContasDoMes()
        {
            
            try
            {
                Cards.Clear();
                var relatorio = await _relatorioMesService.ObtenhaRelatorioDoMes(Moeda.ID, Data.Month, Data.Year); 
                var acumulado = relatorio.AcumuladoDoUltimoMes;
                var totalEntradas = (decimal)0;
                var totalSaidas = (decimal)0;

                PodeAdicionarContas = relatorio.BaixaDoMes == null;
                MesDisponivelParaBaixar = relatorio.BaixaDoMes == null && 
                                            DateTime.Now.Date > new DateTime(Data.Year, Data.Month, 1).AddMonths(1).AddDays(-1);
                Contas = relatorio.Lancamentos.Count();

                AcumuladoDoUltimoMes = acumulado;
                foreach (var lancamento in relatorio.Lancamentos.GroupBy(x => x.Data.Day).OrderBy(x => x.Key))
                {
                    var despesas = lancamento.Where(x => x.TipoLancamento == Core.Enumeradores.TipoDeContaEnum.Saida).Sum(x => x.Valor);
                    var receitas = lancamento.Where(x => x.TipoLancamento == Core.Enumeradores.TipoDeContaEnum.Entrada).Sum(x => x.Valor);

                    var lancamentos = lancamento.Select(x => new DayCard()
                    {
                        Descricao = x.Descricao,
                        Nome = x.Nome,
                        Valor = x.Valor,
                        Direcao = x.TipoLancamento == Core.Enumeradores.TipoDeContaEnum.Entrada ? "+" : "-",
                        Cor = Color.FromRgba(AppUtils.DecidaAMelhorCor(x.TipoLancamento, x.Baixado)),
                        Lancamento = x
                    }).ToList();

                    var cardSection = new CardSection($"Dia {lancamento.Key}", lancamentos)
                    {
                        TotalDoDia = acumulado
                    };

                    Cards.Add(cardSection);

                    acumulado = acumulado + receitas - despesas;
                    totalEntradas += receitas;
                    totalSaidas += despesas;
                }
                TotalFinalDoMes = acumulado;
                TotalEntradasFinalDoMes = totalEntradas;
                TotalSaidasFinalDoMes = totalSaidas;
            }
            catch (Exception ex)
            {
                await AppPopupPage.ShowErro("Erro", ex.Message);
            } 
        } 
    }
}
