using Core.Interfaces.Repository;
using Core.Model;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using SQLiteDB.Migrations;
using SQLiteDB.SQLiteModels;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace SQLiteDB.Repository
{
    public class FechamentoRepository : BaseRepository<BaixaLiteModel>, IFechamentoRepository
    {
        public FechamentoRepository(IDBTransaction dBTransaction) : base(dBTransaction)
        {
        }

        public Task ApagueFechamentosDaMoedaAsync(string iDMoeda, System.Data.IDbTransaction? transaction)
        {
            if (transaction != null && transaction is System.Data.Common.DbTransaction dbTransaction)
            {
                DataBaseTransaction.UseTransaction(dbTransaction);
            }
            throw new NotImplementedException();
        }

        public async Task<Baixa> ObtenhaFechamentoDoUltimoMes(string idMoeda, int mes, int ano)
        {
            var query = FormattableStringFactory.Create(@"
SELECT 
*
FROM BAIXA WHERE DIA = {0} AND MES = {1} AND MOEDAID = {2}", mes, ano, idMoeda);

            var baixa = await DataBaseTransaction.SqlQuery<BaixaLiteModel>(query).FirstOrDefaultAsync();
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

