using Core.Model;

namespace Core.Interfaces.Services
{
    public interface ICadastroLancamentoService
    {
        Task<int> SalveAsync(Lancamento lancamentos );
        Task<int> SalveAsync(List<Lancamento> lancamentos );
        Task<int> BaixeLancamento(Lancamento lancamento);
        Task<int> ExcluaLancamento(string idLancamento);
        Task<int> ExcluaSerieDeLancamentos(string iDCommandos);
    }
}
