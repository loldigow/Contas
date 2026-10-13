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
    public class LancamentoRepository : BaseRepository<LancamentoLiteModel>, ILancamentoRepository
    {  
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
            var elements = await _db.Database.SqlQuery<LancamentoLiteModel>(query).ToListAsync();
            return elements.Select(e => LancamentoMapper.FromLancamentoLiteModel(e)).ToList();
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
            var oldLancamento = await GetById(lancamento.ID); 
            if (oldLancamento == null) 
            {
                return 0; 
            }

            var newLancamento = LancamentoMapper.FromLancamento(lancamento);

            var updateQuery = CreateUpdateQuery(oldLancamento, newLancamento); 
            return await _db.Database.ExecuteSqlAsync(updateQuery);
        }

        private async Task<int> InsertAsync(Lancamento lancamento)
        {
            var queryFormadata = CreateInsertQuery(LancamentoMapper.FromLancamento(lancamento));
            return await _db.Database.ExecuteSqlAsync(queryFormadata); 
        }

        public async Task<int> BaixeLancamento(Lancamento lancamento)
        {
            var query = @"
UPDATE LANCAMENTO 
SET BAIXADO = {0},
VALORBAIXA = {1}
WHERE ID = {2}";
            var queryFormadata = FormattableStringFactory.Create(query, lancamento.Baixado, lancamento.ValorBaixa, lancamento.ID);
            return await _db.Database.ExecuteSqlAsync(queryFormadata);
        }

        public async Task<int> ExcluaLancamento(string idLancamento)
        {
            var query = @"DELETE FROM LANCAMENTO WHERE ID = {0}";
            var queryFormadata = FormattableStringFactory.Create(query, idLancamento);
            return await _db.Database.ExecuteSqlAsync(queryFormadata);
        }

        public async Task<int> ExcluaSerieDeLancamentos(string iDCommandos)
        {
            var query = @"
DELETE FROM LANCAMENTO
WHERE COMMANDOID = {0}
  AND BAIXADO = 0";
            var queryFormadata = FormattableStringFactory.Create(query, iDCommandos);
            return await _db.Database.ExecuteSqlAsync(queryFormadata);
        }

        public async Task<Lancamento> GetLancamento(string idLancamento)
        { 
            var query = FormattableStringFactory.Create(@$"
SELECT 
{ObtenhaPropriedadesFromEntity<LancamentoLiteModel>()}
FROM LANCAMENTO 
WHERE ID = {{0}}", idLancamento);
            var element = await _db.Database.SqlQuery<LancamentoLiteModel>(query).FirstOrDefaultAsync();
            return element != null ? LancamentoMapper.FromLancamentoLiteModel(element) : null;
        }
    }
}
