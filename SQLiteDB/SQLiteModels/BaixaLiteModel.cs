using System.ComponentModel.DataAnnotations.Schema;

namespace SQLiteDB.SQLiteModels
{
    [Table("Baixa")]
    public class BaixaLiteModel : SqlLiteModel
    {
        
        public int Dia { get; set; }
        public int Mes { get; set; }
        public int Ano { get; set; }

        public decimal ValorEsperado { get; set; }
        public decimal ValorReal { get; set; }
    }
}
