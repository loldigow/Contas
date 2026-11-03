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
        public MoedasRepository(IDBTransaction dBTransaction) : base(dBTransaction)
        {
        }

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
            return await DataBaseTransaction.ExecuteSqlAsync(updateQuery);
        }

        private async Task<int> InsertAsync(Moeda moeda)
        {
            var queryFormadata = CreateInsertQuery(MoedaLiteModel.FromMoeda(moeda));
            return await DataBaseTransaction.ExecuteSqlAsync(queryFormadata);
        }

        public async Task<List<MoedaInfoDTO>> GetMoedasInfo()
        {
            var query = $@"SELECT 
M.Id AS {nameof(MoedaInfoDTO.IDMoeda)},
M.Name AS {nameof(MoedaInfoDTO.Name)},
(SELECT COUNT(1) FROM Lancamento l WHERE MoedaID = M.ID) AS {nameof(MoedaInfoDTO.QuantidadeLancamentos)},
(SELECT SUM(L.VALOR) FROM Lancamento l WHERE MoedaID = M.ID)  AS {nameof(MoedaInfoDTO.Total)},
M.Simbolo as {nameof(MoedaInfoDTO.Simbolo)} 
FROM MOEDA M";

            var formatedString = FormattableStringFactory.Create(query);
            return await DataBaseTransaction.SqlQuery<MoedaInfoDTO>(formatedString).ToListAsync();
        }

        public Task<bool> ApagueMoeda(string iDMoeda, System.Data.IDbTransaction? transaction)
        {
            if (transaction != null && transaction is System.Data.Common.DbTransaction dbTransaction)
            {
                DataBaseTransaction.UseTransaction(dbTransaction);
            }

            var query = @"DELETE FROM MOEDA WHERE ID = {0}";
            var queryFormadata = FormattableStringFactory.Create(query, iDMoeda);
            return DataBaseTransaction.ExecuteSqlAsync(queryFormadata).ContinueWith(t => t.Result > 0);

        }

        public async Task<Moeda> GetMoedaAsync(string idMoeda)
        {
            var query = $@"
SELECT 
{ObtenhaPropriedadesFromEntity<MoedaLiteModel>()} 
FROM MOEDA WHERE ID = {{0}}";

            var formatedString = FormattableStringFactory.Create(query, idMoeda);
            var moeda = await DataBaseTransaction.SqlQuery<MoedaLiteModel>(formatedString).FirstOrDefaultAsync();
            return MoedaLiteModel.FromMoedaLiteModel(moeda);
        }
    }
}
