using Core.Models;

namespace Core.Interfaces.Repository
{
    public interface IProximosLancamentosRepository  
    {
        Task<List<ProximosLancamentos>> ObtenhaProximosLancamentos();
    }
}
