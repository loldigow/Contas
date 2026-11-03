using Core.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;
using NewSqlLiteDB.Exceptions;
using NewSqlLiteDB.Mapping;
using NewSqlLiteDB.SQLiteModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace NewSqlLiteDB.Repository
{
    public class BaseRepository<SourceEntity, TargetEntity> : IRepository<TargetEntity> where SourceEntity : SqlLiteModel where TargetEntity : class
    {
        protected SqlLiteDBContext _dbContext;
        public BaseRepository(SqlLiteDBContext dBContext)
        {
            _dbContext = dBContext;
        }

        public IList<TargetEntity> All()
        {
            var query = $@"
SELECT 
{ObtenhaPropriedadesFromEntity<SourceEntity>()} 
FROM {GetTableName()}";
            var formatedString = FormattableStringFactory.Create(query);
            var elements = _dbContext.Database.SqlQuery<SourceEntity>(formatedString);
            return elements.Select(x => Mapper.From<SourceEntity, TargetEntity>(x)).ToList();
        }

        public async Task<IList<TargetEntity>> AllAsync()
        {
            var query = $@"
SELECT 
{ObtenhaPropriedadesFromEntity<SourceEntity>()} 
FROM {GetTableName()}";
            var formatedString = FormattableStringFactory.Create(query);
            var elements = await _dbContext.Database.SqlQuery<SourceEntity>(formatedString).ToListAsync();
            return elements.Select(x => Mapper.From<SourceEntity, TargetEntity>(x)).ToList();
        }

        public void Delete(string id)
        { 
            var query = $"DELETE FROM {GetTableName()} WHERE ID =  {{0}}"; 
            var queryFormadata = FormattableStringFactory.Create(query, id);
            _dbContext.Database.ExecuteSql(queryFormadata);
        }

        public async Task DeleteAsync(string id)
        { 
            var query = $"DELETE FROM {GetTableName()} WHERE ID =  {{0}}";
            var queryFormadata = FormattableStringFactory.Create(query, id);
            await _dbContext.Database.ExecuteSqlAsync(queryFormadata);
        }

        public TargetEntity Get(string id)
        {
            var formatedString = FormattableStringFactory.Create("");
            var element = _dbContext.Database.SqlQuery<SourceEntity>(formatedString).FirstOrDefault();
            return Mapper.From<SourceEntity, TargetEntity>(element);
        }

        public async Task<TargetEntity> GetAsync(string id)
        {
            var formatedString = FormattableStringFactory.Create("");
            var element = await _dbContext.Database.SqlQuery<SourceEntity>(formatedString).FirstOrDefaultAsync();
            return Mapper.From<SourceEntity, TargetEntity>(element);
        }

        public string ObtenhaPropriedadesFromEntity<SourceEntity>()
        {
            var listaDepropriedades = typeof(SourceEntity).GetProperties();
            return string.Join(", ", listaDepropriedades.Select(p => p.Name));
        }

        private void Save(SourceEntity entity)
        {
            var queryInsert = CreateInsertQuery(entity);
            _dbContext.Database.ExecuteSql(queryInsert);
        }

        private void Update(SourceEntity entity)
        {
            var oldLancamento = Get(entity.Id);
            if (oldLancamento == null)
            {
                return;
            }

            var newLancamento = Mapper.From<TargetEntity, SourceEntity>(oldLancamento);

            var updateQuery = CreateUpdateQuery(newLancamento, entity);
            _dbContext.Database.ExecuteSql(updateQuery);
        }
        private async Task SaveAsync(SourceEntity entity)
        {
            var queryInsert = CreateInsertQuery(entity);
            await _dbContext.Database.ExecuteSqlAsync(queryInsert);
        }

        private async Task UpdateAsync(SourceEntity entity)
        {
            var oldLancamento = Get(entity.Id);
            if (oldLancamento == null)
            {
                return;
            }

            var newLancamento = Mapper.From<TargetEntity, SourceEntity>(oldLancamento);

            var updateQuery = CreateUpdateQuery(newLancamento, entity);
            await _dbContext.Database.ExecuteSqlAsync(updateQuery);
        }

        public void Save(TargetEntity entity)
        {
            var sourceEntity = Mapper.From<TargetEntity, SourceEntity>(entity);
            if(string.IsNullOrEmpty(sourceEntity.Id))
            {
                sourceEntity.Id = Guid.NewGuid().ToString();
                Save(sourceEntity);
            }
            else
            {
                Update(sourceEntity);
            } 
        }

        public async Task SaveAsync(TargetEntity entity)
        {
            var sourceEntity = Mapper.From<TargetEntity, SourceEntity>(entity);
            if (string.IsNullOrEmpty(sourceEntity.Id))
            {
                sourceEntity.Id = Guid.NewGuid().ToString();
                await SaveAsync(sourceEntity);
            }
            else
            {
                await UpdateAsync(sourceEntity);
            }
        }

        public void Update(TargetEntity targetEntity)
        {
            var sourceEntity = Mapper.From<TargetEntity, SourceEntity>(targetEntity);
            Update(sourceEntity);
        }

        public async Task UpdateAsync(TargetEntity targetEntity)
        {
            var sourceEntity = Mapper.From<TargetEntity, SourceEntity>(targetEntity);
            await UpdateAsync(sourceEntity);
        }

        public static FormattableString CreateInsertQuery(SourceEntity entidade)
        {
            string tabela = GetTableName();

            List<object> parametros = new List<object>();
            int i = 0;
            var propriedades = new List<string>();
            var valuesSequencies = new List<string>();
            var valores = new List<object>();
            foreach (var propriedade in typeof(SourceEntity).GetProperties())
            {
                if (propriedade.GetValue(entidade) != null)
                {
                    propriedades.Add(propriedade.Name);
                    valuesSequencies.Add($"{{{i++}}}");
                    valores.Add(propriedade.GetValue(entidade));
                }

            }

            return FormattableStringFactory.Create($"INSERT INTO {tabela} ({string.Join(",", propriedades)}) VALUES ({string.Join(",", valuesSequencies)})", valores.ToArray());
        }



        public static FormattableString CreateUpdateQuery(SourceEntity oldEntity, SourceEntity newEntity)
        {
            string tabela = GetTableName();
            var parametros = new List<object>();
            int i = 0;
            var propriedades = new List<string>();

            foreach (var propriedade in typeof(SourceEntity).GetProperties().Where(p => p.GetCustomAttribute<KeyAttribute>() == null))
            {
                var oldProperty = propriedade.GetValue(oldEntity);
                var newProperty = propriedade.GetValue(newEntity);

                if (object.Equals(newProperty, oldProperty))
                {
                    continue;
                }


                var representacaoValor = "{" + i++ + "}";
                propriedades.Add($"{propriedade.Name} = {representacaoValor}");

                parametros.Add(propriedade.GetValue(newEntity));
            }








            var chaveProperty = typeof(SourceEntity).GetProperties().FirstOrDefault(p => p.GetCustomAttribute<KeyAttribute>() != null);
            if (chaveProperty == null)
            {
                throw new SqlLiteException("Não foi definido nenhuma chave para o model");
            }


            var chave = chaveProperty.Name;
            var seqChave = "{" + i + "}";

            parametros.Add(chaveProperty.GetValue(newEntity));

            var where = $" {chave} = {seqChave}";

            var arrayProperties = parametros.ToArray();



            return FormattableStringFactory.Create($"UPDATE {tabela} SET {string.Join(",", propriedades)} WHERE {where}", arrayProperties);
        }

        private static string GetTableName()
        {
            var tabelaProperty = typeof(SourceEntity)
       .GetCustomAttribute<TableAttribute>();

            if (tabelaProperty == null)
            {
                throw new SqlLiteException("Não foi definido nenhuma tabela para o model");
            }
            return tabelaProperty.Name;
        }
    }
}
