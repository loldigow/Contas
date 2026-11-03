using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NewSqlLiteDB.SQLiteModels
{
    [Table("Baixa")]
    public class BaixaLiteModel : SqlLiteModel
    {
        
        public int Dia { get; set; }
        public int Mes { get; set; }
        public int Ano { get; set; }

        public decimal ValorEsperado { get; set; }
        public decimal ValorReal { get; set; }
         
        [MaxLength(36)]
        public string MoedaId { get; set; }
    }
}
