using Core.Interfaces.Repository;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using NewSqlLiteDB.SQLiteModels;
using System.Runtime.CompilerServices;

namespace NewSqlLiteDB.Repository
{
    public class PerfilRepository : BaseRepository<PerfilLiteModel, Perfil>, IPerfilRepository
    {
        public PerfilRepository(SqlLiteDBContext dBContext) : base(dBContext)
        {
        }

        public async Task<Perfil> GetPerfilAsync()
        {
            var query = FormattableStringFactory.Create(@$"
SELECT 
{ObtenhaPropriedadesFromEntity<PerfilLiteModel>()}
FROM PERFIL");

            var elements = await _dbContext.Database.SqlQuery<PerfilLiteModel>(query).ToListAsync();
            if (elements.Any())
            {
                return PerfilLiteModel.FromPerfilLiteModel(elements.First());
            }
            return null;
        } 
    }
}
