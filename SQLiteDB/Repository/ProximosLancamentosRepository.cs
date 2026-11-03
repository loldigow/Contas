using Core.Interfaces.Repository;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using SQLiteDB.SQLiteModels;
using System.Runtime.CompilerServices;

namespace SQLiteDB.Repository
{
    public class ProximosLancamentosRepository : BaseRepository<SqlLiteModel>, IProximosLancamentosRepository
    {
        public ProximosLancamentosRepository(IDBTransaction dBTransaction) : base(dBTransaction)
        {
        }

        public async Task<List<ProximosLancamentos>> ObtenhaProximosLancamentos()
        {
            var query = @$"
SELECT 
L.ID,
L.DATALANCAMENTO ,
L.NOME ,
L.VALOR,
M.SIMBOLO,
L.BAIXADO,
L.TIPOLANCAMENTO as {nameof(ProximosLancamentos.TipoDeConta)}
FROM LANCAMENTO L
INNER JOIN MOEDA M ON L.MOEDAID = M.ID  
WHERE L.DATALANCAMENTO >= {{0}}
ORDER BY DATALANCAMENTO
LIMIT 15";
            var formatedString = FormattableStringFactory.Create(query, DateTime.Now.Date);
            return await DataBaseTransaction.SqlQuery<ProximosLancamentos>(formatedString).ToListAsync();
        }
    }
}
