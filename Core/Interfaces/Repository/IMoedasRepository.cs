using Core.Models;

namespace Core.Interfaces.Repository
{
    public interface IMoedasRepository
    {
        public Task<List<Moeda>> GetMoedas();
        public Task<int> Salve(Moeda moeda);
    }
}
