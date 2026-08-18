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

        public async Task<int> BaixeLancamento(Lancamento lancamento)
        {
            return await _repo.BaixeLancamento(lancamento);
        }

        public async Task<int> ExcluaLancamento(string idLancamento)
        {
            return await _repo.ExcluaLancamento(idLancamento);
        }

        public async Task<int> ExcluaSerieDeLancamentos(string iDCommandos)
        {
            return await _repo.ExcluaSerieDeLancamentos(iDCommandos);
        }

        public async Task<int> SalveAsync(Lancamento lancamento)
        {
            if (lancamento.TipoLancamento == Enumeradores.TipoDeContaEnum.Entrada)
                lancamento.Baixado = true; 
            return await _repo.SalveAsync(lancamento);
        } 

        public async Task<int> SalveAsync(List<Lancamento> lancamentos)
        {
            var total = 0;
            var comandoGuid = Guid.NewGuid().ToString();
            foreach (var lancamento in lancamentos)
            {
                lancamento.CommandoID = comandoGuid;
                total += await _repo.SalveAsync(lancamento);
            }
            return total;
        }
    }
}
