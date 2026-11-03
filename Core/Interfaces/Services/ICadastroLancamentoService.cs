using Core.Model;

namespace Core.Interfaces.Services
{
    public interface ICadastroLancamentoService
    {
        Task SalveLancamentoAsync(Lancamento lancamentos );
        Task SalveSerieDeLancamentosAsync(List<Lancamento> lancamentos );
        Task BaixeLancamentoAsync(Lancamento lancamento);
        Task ExcluaLancamentoAsync(string idLancamento);
        Task ExcluaSerieDeLancamentosAsync(string iDCommandos);
    }
}
