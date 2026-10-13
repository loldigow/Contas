using Core.DTO;
using Core.Interfaces.Repository; 
using Core.Models;
using Microsoft.EntityFrameworkCore;
using SQLiteDB.SQLiteModels; 

namespace SQLiteDB.Repository
{
    public class MoedasRepository : BaseRepository<MoedaLiteModel>, IMoedasRepository
    {
        public async Task<List<Moeda>> GetMoedas()
        {
            var moedas = await All();
            return moedas.Select(x => MoedaLiteModel.FromMoedaLiteModel(x)).ToList();
        }

        public async Task<int> Salve(Moeda moeda)
        {
            if (string.IsNullOrEmpty(moeda.ID))
            {
                moeda.ID = Guid.NewGuid().ToString();
                return await InsertAsync(moeda);
            }
            else
            {
                return await UpdateAsync(moeda);
            }
        }

        private async Task<int> UpdateAsync(Moeda moeda)
        {
            var oldLancamento = await GetById(moeda.ID);
            if (oldLancamento == null)
            {
                return 0;
            }

            var newLancamento = MoedaLiteModel.FromMoeda(moeda);

            var updateQuery = CreateUpdateQuery(oldLancamento, newLancamento);
            return await _db.Database.ExecuteSqlAsync(updateQuery);
        }

        private async Task<int> InsertAsync(Moeda moeda)
        {
            var queryFormadata = CreateInsertQuery(MoedaLiteModel.FromMoeda(moeda));
            return await _db.Database.ExecuteSqlAsync(queryFormadata);
        }

        public Task<List<MoedaInfoDTO>> GetMoedasInfo()
        {
            throw new NotImplementedException();
        }

        public Task<bool> ApagueMoeda(string iDMoeda)
        {
            throw new NotImplementedException();
        }
    }
}
