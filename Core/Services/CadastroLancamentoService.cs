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
         

        public async Task BaixeLancamentoAsync(Lancamento lancamento)
        {
            await _repo.BaixeLancamento(lancamento);
        }

        public async Task ExcluaLancamentoAsync(string idLancamento)
        {
            await _repo.ExcluaLancamento(idLancamento);
        }

        public async Task ExcluaSerieDeLancamentosAsync(string iDCommandos)
        {
            await _repo.ExcluaSerieDeLancamentos(iDCommandos);
        }

        public async Task SalveLancamentoAsync(Lancamento lancamento)
        {
            if (lancamento.TipoLancamento == Enumeradores.TipoDeContaEnum.Entrada)
                lancamento.Baixado = true; 
            await _repo.SaveAsync(lancamento);
        } 

        public async Task SalveSerieDeLancamentosAsync(List<Lancamento> lancamentos)
        { 
            var comandoGuid = Guid.NewGuid().ToString();
            foreach (var lancamento in lancamentos)
            {
                lancamento.CommandoID = comandoGuid;
                await _repo.SaveAsync(lancamento);
            } 
        }
    }
}
