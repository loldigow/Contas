using Core.Interfaces.Repository;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using NewSqlLiteDB.SQLiteModels;
using System.Runtime.CompilerServices;

namespace NewSqlLiteDB.Repository
{
    public class ProximosLancamentosRepository :  IProximosLancamentosRepository
    {
        SqlLiteDBContext _dBContext;
        public ProximosLancamentosRepository(SqlLiteDBContext dBContext)  
        {
            _dBContext = dBContext;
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
            return await _dBContext.Database.SqlQuery<ProximosLancamentos>(formatedString).ToListAsync();
        }
    }
}
