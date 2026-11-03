using System.ComponentModel.DataAnnotations;

namespace NewSqlLiteDB.SQLiteModels
{
    public class SqlLiteModel
    {
        [Key]
        [MaxLength(36)]
        public string Id { get; set; }
    }
}
