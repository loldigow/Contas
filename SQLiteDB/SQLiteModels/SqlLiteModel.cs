using System.ComponentModel.DataAnnotations;

namespace SQLiteDB.SQLiteModels
{
    public class SqlLiteModel
    {
        [Key]
        [MaxLength(36)]
        public string Id { get; set; }
    }
}
