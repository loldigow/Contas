using Core.Interfaces.Repository;
using Core.Models;

namespace SQLiteDB.Repository
{
    public class MoedasRepository : IMoedasRepository
    {
        public async Task<List<Moeda>> GetMoedas()
        {
            await Task.Delay(1000);
            return new List<Moeda>();
        }

        public Task<int> Salve(Moeda moeda)
        {
            throw new NotImplementedException();
        }
    }
}
