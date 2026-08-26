using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Models;

namespace Contas.AppCore.Models
{
    public partial class MoedaAppModel : ObservableObject
    {
        [ObservableProperty]
        string nome;

        [ObservableProperty]
        string sigla;

        public string ID { get; set; }
        public string Simbolo { get; set; }

        public Moeda Moeda { get; set; }

        internal static MoedaAppModel FromMoeda(Moeda moeda)
        {
            return new MoedaAppModel()
            {
                Nome = moeda.Name,
                Sigla = moeda.Sigla,
                ID = moeda.ID,
                Simbolo = moeda.Simbolo,
                Moeda = moeda
            };
        }
    }
}
