using CommunityToolkit.Mvvm.ComponentModel;
using Core.Enumeradores;
using Core.Model;

namespace Contas.AppCore.Models
{
    public partial class LancamentoAppModel : ObservableObject
    {
        [ObservableProperty]
        string nome;

        [ObservableProperty]
        DateTime data;

        [ObservableProperty]
        decimal valor;

        [ObservableProperty]
        string observacao;

        [ObservableProperty]
        TipoDeContaEnum tipoLancamento;

        public string ID { get; set; } 
        public Lancamento Lancamento { get; set; }
        public string MoedaId { get; set; }

        public LancamentoAppModel()
        {

        }
        public LancamentoAppModel(Lancamento lancamento)
        {
            ID = lancamento.ID;
            Nome = lancamento.Nome;
            Observacao = lancamento.Descricao;
            Valor = lancamento.Valor;
            Data = lancamento.Data;
            TipoLancamento = lancamento.TipoLancamento;
            Lancamento = lancamento;
        }
    }
}
