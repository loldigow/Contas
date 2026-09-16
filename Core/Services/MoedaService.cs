using Core.Interfaces;
using Core.Interfaces.Repository;
using Core.Interfaces.Services;

namespace Core.Services
{
    public class MoedaService : IMoedaService
    {
        readonly IMoedasRepository _moedasRepository;
        public MoedaService(IMoedasRepository moedasRepository)
        {
            _moedasRepository = moedasRepository;
        }
        public async Task<bool> ApagueMoedaAsync(string IDMoeda)
        {
            return await _moedasRepository.ApagueMoeda(IDMoeda);
        }
    }
}
