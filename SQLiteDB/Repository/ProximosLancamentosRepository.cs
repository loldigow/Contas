using Core.Interfaces.Repository;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using SQLiteDB.SQLiteModels;
using System.Runtime.CompilerServices;

namespace SQLiteDB.Repository
{
    public class ProximosLancamentosRepository : BaseRepository<SqlLiteModel>, IProximosLancamentosRepository
    {
        public async Task<List<ProximosLancamentos>> ObtenhaProximosLancamentos()
        {
            var query = @$"
SELECT 
L.ID,
L.DATALANCAMENTO ,
L.NOME ,
L.VALOR,
M.SIMBOLO,
L.TIPOLANCAMENTO as {(nameof(ProximosLancamentos.TipoDeConta))}
FROM LANCAMENTO L
INNER JOIN MOEDA M ON L.MOEDAID = M.ID  
ORDER BY DATALANCAMENTO DESC
LIMIT 15";
            var formatedString = FormattableStringFactory.Create(query);
            return await _db.Database.SqlQuery<ProximosLancamentos>(formatedString).ToListAsync();
        }
    }
}
