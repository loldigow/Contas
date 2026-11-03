using Core.Interfaces.Repository;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using NewSqlLiteDB.SQLiteModels;
using System.Runtime.CompilerServices;

namespace NewSqlLiteDB.Repository
{
    public class FechamentoRepository : BaseRepository<BaixaLiteModel, Baixa>, IFechamentoRepository
    {
        public FechamentoRepository(SqlLiteDBContext dBContext) : base(dBContext)
        {
        } 

        public Task ApagueFechamentosDaMoedaAsync(string iDMoeda, IDbContextTransaction? transaction = null)
        {
            if (transaction != null && transaction is System.Data.Common.DbTransaction dbTransaction)
            {
                _dbContext.Database.UseTransaction(dbTransaction);
            }
            throw new NotImplementedException();
        }

        public async Task<Baixa> ObtenhaFechamentoDoUltimoMes(string idMoeda, int mes, int ano)
        {
            var query = FormattableStringFactory.Create(@"
SELECT 
*
FROM BAIXA WHERE DIA = {0} AND MES = {1} AND MOEDAID = {2}", mes, ano, idMoeda);

            var baixa = await _dbContext.Database.SqlQuery<BaixaLiteModel>(query).FirstOrDefaultAsync();
            if(baixa != null)
            {
                return new Baixa()
                {
                    Id = baixa.Id,
                    Dia = baixa.Dia,
                    Mes = baixa.Mes,
                    Ano = baixa.Ano,
                    ValorEsperado = baixa.ValorEsperado,
                    ValorReal = baixa.ValorReal
                };
            }
            return null;
        }
    }
}

