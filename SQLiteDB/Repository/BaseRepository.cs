using Core.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SQLiteDB.Exceptions;
using SQLiteDB.SQLiteModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Data.Common;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace SQLiteDB.Repository
{
    public class BaseRepository<TEntity> where TEntity : SqlLiteModel 
    { 

        public BaseRepository(IDBTransaction dBTransaction)
        { 
            if(dBTransaction is SqlLiteDbTransaction dbTransaction)
            {
                this.DataBaseTransaction = dbTransaction.Database;
            }
        }

        public static string ObtenhaPropriedadesFromEntity<TEntity>() where TEntity : SqlLiteModel
        {
            var listaDepropriedades = typeof(TEntity).GetProperties();
            return string.Join(", ", listaDepropriedades.Select(p => p.Name));

        }

        public static FormattableString CreateInsertQuery(TEntity entidade)
        {
            string tabela = GetTableName();

            List<object> parametros = new List<object>();
            int i = 0;
            var propriedades = new List<string>();
            var valuesSequencies = new List<string>();
            var valores = new List<object>(); 
            foreach (var propriedade in typeof(TEntity).GetProperties())
            {
                if (propriedade.GetValue(entidade) != null)
                { 
                    propriedades.Add(propriedade.Name);
                    valuesSequencies.Add($"{{{i++}}}");
                    valores.Add(propriedade.GetValue(entidade));
                }

            }  

            return FormattableStringFactory.Create($"INSERT INTO {tabela} ({string.Join(",", propriedades)}) VALUES ({string.Join(",",valuesSequencies)})", valores.ToArray());
        }



        public static FormattableString CreateUpdateQuery(TEntity oldEntity, TEntity newEntity)
        {
            string tabela = GetTableName();
            var parametros = new List<object>();
            int i = 0;
            var propriedades = new List<string>();

            foreach (var propriedade in typeof(TEntity).GetProperties().Where(p => p.GetCustomAttribute<KeyAttribute>() == null))
            {
                var oldProperty = propriedade.GetValue(oldEntity);
                var newProperty = propriedade.GetValue(newEntity);

                if(object.Equals(newProperty,oldProperty))
                {
                    continue;
                }
                 

                var representacaoValor = "{" + i++ + "}";
                propriedades.Add($"{propriedade.Name} = {representacaoValor}");

                parametros.Add(propriedade.GetValue(newEntity));
            }








            var chaveProperty = typeof(TEntity).GetProperties().FirstOrDefault(p => p.GetCustomAttribute<KeyAttribute>() != null);
            if (chaveProperty == null)
            {
                throw new AppSqlLiteException("Não foi definido nenhuma chave para o model");
            }


            var chave = chaveProperty.Name;
            var seqChave = "{" + i + "}";

            parametros.Add(chaveProperty.GetValue(newEntity));

            var where = $" {chave} = {seqChave}";

            var arrayProperties = parametros.ToArray();



            return FormattableStringFactory.Create($"UPDATE {tabela} SET {string.Join(",", propriedades)} WHERE {where}", arrayProperties);
        }

        protected async Task<TEntity?> GetById(string id)
        {
            var query = $@"
SELECT {ObtenhaPropriedadesFromEntity<TEntity>()} 
FROM {GetTableName()}
WHERE {nameof(SqlLiteModel.Id)} = {{0}}";

            var formatedString = FormattableStringFactory.Create(query, id);
            var elemento = await DataBaseTransaction.SqlQuery<TEntity>(formatedString).ToListAsync();
            return elemento?.FirstOrDefault();
        }

        protected async Task<List<TEntity>> All()
        {
            var query = $@"
SELECT 
{ObtenhaPropriedadesFromEntity<TEntity>()} 
FROM {GetTableName()}";

            var formatedString = FormattableStringFactory.Create(query);
            return await DataBaseTransaction.SqlQuery<TEntity>(formatedString).ToListAsync();

        }


        private static string GetTableName()
        {
            var tabelaProperty = typeof(TEntity)
       .GetCustomAttribute<TableAttribute>();

            if (tabelaProperty == null)
            {
                throw new AppSqlLiteException("Não foi definido nenhuma tabela para o model");
            }
            return tabelaProperty.Name;
        }
       //protected DbConnection DbConnection => _db.Database.GetDbConnection();

        public DatabaseFacade DataBaseTransaction { get; }
    }
}
