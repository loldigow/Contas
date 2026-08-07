using CommunityToolkit.Mvvm.ComponentModel;

namespace Contas.AppCore.Models
{
    public partial class ParcelaAppModel : ObservableObject
    {
        public int Parcela { get; set; }
        [ObservableProperty]
        DateTime data;
    }
}
