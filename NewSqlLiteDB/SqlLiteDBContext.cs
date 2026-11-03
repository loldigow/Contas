using Core.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite.Infrastructure.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using NewSqlLiteDB.SQLiteModels;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace NewSqlLiteDB
{
    public class SqlLiteDBContext : DbContext, IDbContext
    {
        public SqlLiteDBContext(DbContextOptions<SqlLiteDBContext> options) : base(options) 
        {
            var sqliteOptions = options  .FindExtension<SqliteOptionsExtension>();

            var connectionString = sqliteOptions?.ConnectionString;
            var dataSource = sqliteOptions?.Connection?.DataSource;
        }

        public Core.Interfaces.Repository.IDbContextTransaction BeginTransaction()
        {
            return new SqlLiteDbContextTransaction(this.Database.BeginTransaction()); 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var tipoBase = typeof(SqlLiteModel);

            var tipos = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t =>
                    t.IsClass &&
                    !t.IsAbstract &&
                    tipoBase.IsAssignableFrom(t) &&
                    t != tipoBase)
                .ToList();

            foreach (var type in tipos)
            {
                var builder = modelBuilder.Entity(type);

                var tableAttr = type.GetCustomAttribute<TableAttribute>();
                if (tableAttr == null)
                {
                    throw new Exception($"A classe {type.Name} não possui o atributo [Table] definido.");
                }

                builder.ToTable(tableAttr.Name);
            }

            base.OnModelCreating(modelBuilder);
        }

        //public IDbContextTransaction BeginTransaction()
        //{
        //    
        //}
    }
}
