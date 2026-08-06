using Core.Interfaces.Repository;
using Core.Model;

namespace RealmDB.Repository
{
    internal class LancamentoReposityRealm : ILancamentoRepository
    {
        public Task<List<Lancamento>> ObtenhaLancamentosDoMes(int mes, int ano)
        {
            throw new NotImplementedException();
        }

        public Task<int> SalveAsync(Lancamento lancamento)
        {
            throw new NotImplementedException();
        }
    }
}
