using Core.DTO;
using System.Windows.Input;

namespace Contas.AppCore.Models
{
    public class GestaoMoedaCardModel
    {
        public string IDMoeda { get; set; }
        public string Name { get; set; }
        public int QuantidadeLancamentos { get; set; }
        public decimal Total { get; set; }
        public string Simbolo { get; set; }


        public static GestaoMoedaCardModel FromMoedaInfoDTO(MoedaInfoDTO moedaInfoDTO)
        {
            return new GestaoMoedaCardModel
            {
                IDMoeda = moedaInfoDTO.IDMoeda,
                Name = moedaInfoDTO.Name,
                QuantidadeLancamentos = moedaInfoDTO.QuantidadeLancamentos,
                Total = moedaInfoDTO.Total,
                Simbolo = moedaInfoDTO.Simbolo
            };
        }

    }
}
