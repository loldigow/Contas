using Core.Model;
using Core.Models;

namespace Core.Interfaces.Repository
{
    public interface IPerfilRepository : IRepository<Perfil>
    {
        Task<Perfil> GetPerfilAsync(); 
    }
}
