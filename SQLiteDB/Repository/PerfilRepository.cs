using Core.Interfaces.Repository;
using Core.Model;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using SQLiteDB.Mapper;
using SQLiteDB.SQLiteModels;
using System.Runtime.CompilerServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SQLiteDB.Repository
{
    public class PerfilRepository : BaseRepository<PerfilLiteModel>, IPerfilRepository
    {
        public PerfilRepository(IDBTransaction dBTransaction) : base(dBTransaction)
        {
        }

        public async Task<Perfil> GetPerfil()
        {
            var query = FormattableStringFactory.Create(@$"
SELECT 
{ObtenhaPropriedadesFromEntity<PerfilLiteModel>()}
FROM PERFIL");

            var elements = await DataBaseTransaction.SqlQuery<PerfilLiteModel>(query).ToListAsync();
            if (elements.Any())
            {
                return PerfilLiteModel.FromPerfilLiteModel(elements.First());
            }
            return null;
        }

        public async Task Salve(Perfil perfil)
        {

            if (string.IsNullOrEmpty(perfil.ID))
            {
                perfil.ID = Guid.NewGuid().ToString();
                await InsertAsync(perfil);
            }
            else
            {
                await UpdateAsync(perfil);
            }
        }

        private async Task UpdateAsync(Perfil perfil)
        {
            var oldLancamento = await GetById(perfil.ID);
            var newLancamento = PerfilLiteModel.FromPerfil(perfil);

            var updateQuery = CreateUpdateQuery(oldLancamento, newLancamento);
            await DataBaseTransaction.ExecuteSqlAsync(updateQuery);
        }

        private async Task InsertAsync(Perfil perfil)
        {
            var queryFormadata = CreateInsertQuery(PerfilLiteModel.FromPerfil(perfil));
            await DataBaseTransaction.ExecuteSqlAsync(queryFormadata);
        }
    }
}
