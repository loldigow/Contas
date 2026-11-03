using Core.Interfaces.Repository;
using Core.Interfaces.Services;

namespace Core.Services
{
    public class MoedaService : IMoedaService
    {
        private readonly IMoedasRepository _moedasRepository;
        private readonly ILancamentoRepository _lancamentoRepository;
        private readonly IFechamentoRepository _fechamentoRepository;
        private readonly IDbContext _iDBContext;
        public MoedaService(
            IDbContext dbContext,
            IMoedasRepository moedasRepository,
            ILancamentoRepository lancamentoRepository,
            IFechamentoRepository fechamentoRepository)
        {
            _moedasRepository = moedasRepository;
            _lancamentoRepository = lancamentoRepository;
            _fechamentoRepository = fechamentoRepository;
            _iDBContext = dbContext;
        }
        public async Task<bool> ApagueMoedaAsync(string IDMoeda)
        { 
            using (var transac = _iDBContext.BeginTransaction())
            {
                try
                {
                    await _lancamentoRepository.ExcluaLancamentosDaMoedaAsync(IDMoeda, transac);
                    await _fechamentoRepository.ApagueFechamentosDaMoedaAsync(IDMoeda, transac);
                    await _moedasRepository.DeleteAsync(IDMoeda);
                    transac.Commit();
                    return true;
                }
                catch(Exception e)
                {
                    transac.Rollback();
                    throw ;
                }
            }
        }
    }
}
