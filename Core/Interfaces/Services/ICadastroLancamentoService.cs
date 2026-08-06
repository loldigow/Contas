using Core.Model;

namespace Core.Interfaces.Services
{
    public interface ICadastroLancamentoService
    {
        Task<int> SalveAsync(Lancamento lancamento);
    }
}
