using Core.Enumeradores;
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
        public bool Baixado { get; set; }
        public decimal ValorBaixa { get; set; }
        public TipoDeContaEnum TipoLancamento { get; set; }
    }
}
