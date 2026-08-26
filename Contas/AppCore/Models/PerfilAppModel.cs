using CommunityToolkit.Mvvm.ComponentModel;
using Core.Models;

namespace Contas.AppCore.Models
{
    public partial class PerfilAppModel : ObservableObject
    {
        [ObservableProperty]
        string nomeUsuario;

        public Perfil Perfil { get; set; }
    }
}
