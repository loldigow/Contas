using Core.DTO;
using Core.Models;

namespace Core.Interfaces.Repository
{
    public interface IMoedasRepository
    {
        public Task<List<Moeda>> GetMoedas();
        public Task<Moeda> GetMoedaAsync(string idMoeda);
        public Task<int> Salve(Moeda moeda);
        public Task<List<MoedaInfoDTO>> GetMoedasInfo();
        public Task<bool> ApagueMoeda(string iDMoeda);

    }
}
