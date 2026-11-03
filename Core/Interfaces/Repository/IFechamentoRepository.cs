using Core.Models;
using System.Data;

namespace Core.Interfaces.Repository
{
    public interface IFechamentoRepository  : IRepository<Baixa>
    {
        Task ApagueFechamentosDaMoedaAsync(string iDMoeda, IDbContextTransaction? transaction = null);
        Task<Baixa> ObtenhaFechamentoDoUltimoMes(string moeda, int mes, int ano);
    }
}
