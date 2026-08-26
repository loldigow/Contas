using Core.Models;

namespace Core.Interfaces.Repository
{
    public interface IPerfilRepository
    {
        Task<Perfil> GetPerfil();
        Task Salve(Perfil perfil);
    }
}
