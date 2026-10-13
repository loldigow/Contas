using Core.DTO;
using Core.Interfaces.Repository; 
using Core.Models;
using Microsoft.EntityFrameworkCore;
using SQLiteDB.SQLiteModels;
using System.Runtime.CompilerServices;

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

        public async Task<Moeda> GetMoedaAsync(string idMoeda)
        {
            var query = $@"
SELECT 
{ObtenhaPropriedadesFromEntity<MoedaLiteModel>()} 
FROM MOEDA WHERE ID = {{0}}";

            var formatedString = FormattableStringFactory.Create(query, idMoeda); 
            var moeda = await _db.Database.SqlQuery<MoedaLiteModel>(formatedString).FirstOrDefaultAsync();
            return MoedaLiteModel.FromMoedaLiteModel(moeda);
        }
    }
}
