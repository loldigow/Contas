using Core.Models; 

namespace Core.Interfaces.Repository
{
    public interface IFechamentoRepository
    {
        Task ApagueFechamentosDaMoeda(string iDMoeda);
        Task<Baixa> ObtenhaFechamentoDoUltimoMes(string moeda, int mes, int ano);
    }
}
