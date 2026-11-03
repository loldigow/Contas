using Core.Model;
using Core.Models;
using System.Data;

namespace Core.Interfaces.Repository
{
    public interface ILancamentoRepository : IRepository<Lancamento>
    { 
        Task<List<Lancamento>> ObtenhaLancamentosDoMes(string moeda, int mes, int ano);   
        Task<int> BaixeLancamento(Lancamento lancamento);
        Task<int> ExcluaLancamento(string idLancamento, IDbContextTransaction? transaction = null);
        Task<int> ExcluaSerieDeLancamentos(string iDCommandos, IDbContextTransaction? transaction = null);
        Task<Lancamento> GetLancamento(string idLancamento);
        Task ExcluaLancamentosDaMoedaAsync(string iDMoeda, IDbContextTransaction? transaction = null);
    }
}
