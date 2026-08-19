using System.ComponentModel.DataAnnotations.Schema;

namespace SQLiteDB.SQLiteModels
{
    [Table("Moeda")]
    public class MoedaLiteModel : SqlLiteModel
    {
        public string Name { get; set; }
        public string Sigla { get; set; }
        public string Simbolo { get; set; }
    }
}
