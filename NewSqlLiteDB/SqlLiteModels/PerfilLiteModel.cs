using Core.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace NewSqlLiteDB.SQLiteModels
{
    [Table("Perfil")]
    public class PerfilLiteModel : SqlLiteModel
    {
        public string Nome { get; set; }



        public static PerfilLiteModel FromPerfil(Perfil perfil)
        {
            return new PerfilLiteModel()
            {
                Nome = perfil.Nome,
                Id = perfil.ID
            };
        }

        public static Perfil FromPerfilLiteModel(PerfilLiteModel perfil)
        {
            return new Perfil()
            {
                Nome = perfil.Nome,
                ID = perfil.Id
            };
        }
    }
}
