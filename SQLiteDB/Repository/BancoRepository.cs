using Core.Interfaces.Repository;
using Microsoft.EntityFrameworkCore; 

namespace SQLiteDB.Repository
{
    public class BancoRepository : IBancoRepository
    {
        AppDBContext dbContext;
        public BancoRepository(IDBTransaction dBTransaction)
        {
            var teste = dBTransaction.
            dbContext = new AppDBContext();
        }
        public async Task CarregueMigrationAsync()
        {
            await DataBaseTransaction.MigrateAsync();
        }

        public string ExportarBancoDeDados()
        {
            string caminhoBanco = dbContext.CaminhoBanco;
            string caminhoBackup =Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.db"); 
            File.Copy(caminhoBanco, caminhoBackup, overwrite: false);
            return caminhoBackup;
        }

        public string ObtenhaVersao()
        {
            try
            {

                var migrations = dbContext.Database.GetAppliedMigrations();
                return migrations?.LastOrDefault() ?? "Inicial";
            }
            catch (Exception e)
            {
                return "Erro";
            }
        }
    }
}
