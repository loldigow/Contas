using Core.Interfaces.Repository;
using Core.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using SQLiteDB.SQLiteModels;
using System.Runtime.CompilerServices;

namespace SQLiteDB.Repository
{
    public class LancamentoRepository :  BaseRepository<LancamentoLiteModel>, ILancamentoRepository
    { 
        public async Task<List<Lancamento>> ObtenhaLancamentosDoMes(int mes, int ano)
        {
            var inicio = new DateTime(ano, mes, 1);
            var fim = inicio.AddMonths(1).AddDays(-1);
            var query = FormattableStringFactory.Create(@"
SELECT 
*
FROM LANCAMENTO WHERE DATALANCAMENTO BETWEEN {0} AND {1}", inicio, fim);
            var elements = await _db.Database.SqlQuery<LancamentoLiteModel>(query).ToListAsync();
            return elements.Select(e => new Lancamento
            {
                ID = e.Id,
                Nome= e.Nome,
                Data = e.DataLancamento,
                Valor = e.Valor,
                Descricao = e.Descricao,
                TipoLancamento = e.TipoLancamento,
                Baixado = e.Baixado
            }).ToList();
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
            throw new NotImplementedException();
        }

        private async Task<int> InsertAsync(Lancamento lancamento)
        {
            var query = @"INSERT INTO LANCAMENTO (ID,NOME,DESCRICAO,VALOR,DATALANCAMENTO,TIPOLANCAMENTO) 
VALUES ({0},{1},{2},{3},{4},{5})";
            var queryFormadata = FormattableStringFactory.Create(query, lancamento.ID, lancamento.Nome, lancamento.Descricao, lancamento.Valor, lancamento.Data, (int)lancamento.TipoLancamento);
            return await _db.Database.ExecuteSqlAsync(queryFormadata);
        }
    }
}
