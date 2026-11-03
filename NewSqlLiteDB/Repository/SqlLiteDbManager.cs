using Core.Interfaces.Repository;
using Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace NewSqlLiteDB.Repository
{
    public class SqlLiteDbManager   : IDBManager
    {
        SqlLiteDBContext _applicationDBContext;
        public SqlLiteDbManager(IDbContext applicationDBContext)
        {
            if(applicationDBContext is SqlLiteDBContext dbContext)
            {
                _applicationDBContext = dbContext;
            }
        }


        public async Task CarregueMigrationAsync()
        { 
            await _applicationDBContext.Database.MigrateAsync();
        }

        public string ExportarBancoDeDados()
        {

            string caminhoBanco = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "applicacao.db");
            string caminhoBackup = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.db");
            File.Copy(caminhoBanco, caminhoBackup, overwrite: false);
            return caminhoBackup;
        }

        public string ObtenhaVersao()
        {
            try
            {
                var migrations = _applicationDBContext.Database.GetAppliedMigrations();
                return migrations?.LastOrDefault() ?? "Inicial";
            }
            catch (Exception e)
            {
                return "Erro";
            }
        }
    }
}
