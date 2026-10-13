using Core.Model;
using Core.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace SQLiteDB.SQLiteModels
{
    [Table("Moeda")]
    public class MoedaLiteModel : SqlLiteModel
    {
        public string Name { get; set; }
        public string Sigla { get; set; }
        public string Simbolo { get; set; }

        internal static MoedaLiteModel FromMoeda(Moeda moeda)
        {
            return new MoedaLiteModel()
            {
                Id = moeda.ID,
                Name = moeda.Name,
                Sigla = moeda.Sigla,
                Simbolo = moeda.Simbolo,
            };
        }

        internal static Moeda FromMoedaLiteModel(MoedaLiteModel? moedaSqlLiteModel)
        {
            if (moedaSqlLiteModel != null)
            { 
                return new Moeda()
                {
                    ID = moedaSqlLiteModel.Id,
                    Name = moedaSqlLiteModel.Name,
                    Sigla = moedaSqlLiteModel.Sigla,
                    Simbolo = moedaSqlLiteModel.Simbolo,
                };
            }
            return null;
        }
    }
}
