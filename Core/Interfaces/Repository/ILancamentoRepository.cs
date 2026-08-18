using Core.Model;

namespace Core.Interfaces.Repository
{
    public interface ILancamentoRepository
    { 
        Task<List<Lancamento>> ObtenhaLancamentosDoMes(int mes, int ano);   
        Task<int> SalveAsync(Lancamento lancamento); 
        Task<int> BaixeLancamento(Lancamento lancamento);
        Task<int> ExcluaLancamento(string idLancamento);
        Task<int> ExcluaSerieDeLancamentos(string iDCommandos);
    }
}
