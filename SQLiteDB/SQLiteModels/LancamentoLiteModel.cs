using Core.Enumeradores;
using Core.Model;
using Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SQLiteDB.SQLiteModels
{
    [Table("Lancamento")]
    public class LancamentoLiteModel : SqlLiteModel
    {
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataLancamento { get; set; }
        public bool Baixado { get; set; } = false;
        public decimal ValorBaixa { get; set; } = 0;
        public TipoDeContaEnum TipoLancamento { get; set; }
        [MaxLength(36)]
        public string? CommandoID { get; set; }
        public string MoedaID { get; set; }

        internal static LancamentoLiteModel FromLancamento(Lancamento lancamento)
        {
            return new LancamentoLiteModel()
            {
                Id = lancamento.ID,
                Nome = lancamento.Nome,
                Descricao = lancamento.Descricao,
                Valor = lancamento.Valor,
                DataLancamento = lancamento.Data.Date,
                Baixado = lancamento.Baixado,
                ValorBaixa = lancamento.ValorBaixa,
                TipoLancamento = lancamento.TipoLancamento,
                CommandoID = lancamento.CommandoID
            };
        }
    }
}
