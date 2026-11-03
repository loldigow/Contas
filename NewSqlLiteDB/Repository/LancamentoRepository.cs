using Core.Interfaces.Repository;
using Core.Model;
using Microsoft.EntityFrameworkCore;
using NewSqlLiteDB.Mapping;
using NewSqlLiteDB.SQLiteModels;
using System.Runtime.CompilerServices;

namespace NewSqlLiteDB.Repository
{
    public class LancamentoRepository : BaseRepository<LancamentoLiteModel, Lancamento>, ILancamentoRepository
    {
        public LancamentoRepository(SqlLiteDBContext dBContext) : base(dBContext)
        {
        }

        public async Task<List<Lancamento>> ObtenhaLancamentosDoMes(string idMoeda, int mes, int ano)
        {
             var inicio = new DateTime(ano, mes, 1);
            var fim = inicio.AddMonths(1).AddDays(-1);
            var query = FormattableStringFactory.Create(@$"
SELECT 
{ObtenhaPropriedadesFromEntity<LancamentoLiteModel>()}
FROM LANCAMENTO 
WHERE DATALANCAMENTO BETWEEN {{0}} 
AND {{1}} AND MOEDAID = {{2}}", inicio, fim, idMoeda);
            var elements = await _dbContext.Database.SqlQuery<LancamentoLiteModel>(query).ToListAsync();
            return elements.Select(e => Mapper.From<LancamentoLiteModel, Lancamento>(e)).ToList();
        }

        public async Task<int> SalveAsync(Lancamento lancamento)
        { 
            if (string.IsNullOrEmpty(lancamento.ID))
            {
                lancamento.ID = Guid.NewGuid().ToString();
                return await InsertAsync(lancamento);
            }
            else
            {
                return await UpdateAsync(lancamento);
            } 
        }

        private async Task<int> UpdateAsync(Lancamento lancamento)
        {
            var oldLancamento = await GetAsync(lancamento.ID); 
            if (oldLancamento == null) 
            {
                return 0; 
            }

            var newLancamento = Mapper.From<Lancamento, LancamentoLiteModel>(lancamento);
            var newLancamento2 = Mapper.From<Lancamento, LancamentoLiteModel>(oldLancamento);

            var updateQuery = CreateUpdateQuery(newLancamento2, newLancamento); 
            return await _dbContext.Database.ExecuteSqlAsync(updateQuery);
        }

        private async Task<int> InsertAsync(Lancamento lancamento)
        {
            var lancamentoSqlModel = Mapper.From<Lancamento, LancamentoLiteModel>(lancamento);
            var queryFormadata = CreateInsertQuery(lancamentoSqlModel);
            return await _dbContext.Database.ExecuteSqlAsync(queryFormadata); 
        }

        public async Task<int> BaixeLancamento(Lancamento lancamento)
        {
            var query = @"
UPDATE LANCAMENTO 
SET BAIXADO = {0},
VALORBAIXA = {1}
WHERE ID = {2}";
            var queryFormadata = FormattableStringFactory.Create(query, lancamento.Baixado, lancamento.ValorBaixa, lancamento.ID);
            return await _dbContext.Database.ExecuteSqlAsync(queryFormadata);
        }
         

        public async Task<Lancamento> GetLancamento(string idLancamento)
        { 
            var query = FormattableStringFactory.Create(@$"
SELECT 
{ObtenhaPropriedadesFromEntity<LancamentoLiteModel>()}
FROM LANCAMENTO 
WHERE ID = {{0}}", idLancamento);
            var element = await _dbContext.Database.SqlQuery<LancamentoLiteModel>(query).FirstOrDefaultAsync();
            return element != null ? Mapper.From<LancamentoLiteModel, Lancamento>(element) : null;
        }
         

        public async Task<int> ExcluaLancamento(string idLancamento, IDbContextTransaction? transaction = null)
        {
            if (transaction != null && transaction is SqlLiteDbContextTransaction dbTransaction)
            {
                _dbContext.Database.UseTransaction(dbTransaction.Transaction);
            }

            var query = @"DELETE FROM LANCAMENTO WHERE ID = {0}";
            var queryFormadata = FormattableStringFactory.Create(query, idLancamento);
            return await _dbContext.Database.ExecuteSqlAsync(queryFormadata);
        }

        public async Task<int> ExcluaSerieDeLancamentos(string iDCommandos, IDbContextTransaction? transaction = null)
        {
            if (transaction != null && transaction is SqlLiteDbContextTransaction dbTransaction)
            {
                _dbContext.Database.UseTransaction(dbTransaction.Transaction);
            }

            var query = @"
DELETE FROM LANCAMENTO
WHERE COMMANDOID = {0}
  AND BAIXADO = 0";
            var queryFormadata = FormattableStringFactory.Create(query, iDCommandos);
            return await _dbContext.Database.ExecuteSqlAsync(queryFormadata);
        }

        public Task ExcluaLancamentosDaMoedaAsync(string iDMoeda, IDbContextTransaction? transaction = null)
        {
            if (transaction != null && transaction is SqlLiteDbContextTransaction dbTransaction)
            {
                _dbContext.Database.UseTransaction(dbTransaction.Transaction);
            }

            throw new NotImplementedException();
        }
    }
}
