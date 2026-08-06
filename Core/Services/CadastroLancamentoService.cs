using Core.Interfaces.Repository;
using Core.Interfaces.Services;
using Core.Model;

namespace Core.Services
{
    public class CadastroLancamentoService : ICadastroLancamentoService
    {
        ILancamentoRepository _repo;

        public CadastroLancamentoService(ILancamentoRepository lancamentoRepository)
        {
            _repo = lancamentoRepository;
        }

        public async Task<int> SalveAsync(Lancamento lancamento)
        {
            return await _repo.SalveAsync(lancamento);
        }
    }
}
