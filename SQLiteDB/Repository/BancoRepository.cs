using Core.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace SQLiteDB.Repository
{
    public class BancoRepository : IBancoRepository
    {
        AppDBContext dbContext;
        public BancoRepository()
        {
            dbContext = new AppDBContext();
        }
        public async Task CarregueMigrationAsync()
        {
            await dbContext.Database.MigrateAsync();
        }

        public string ObtenhaVersao()
        {
            var migrations = dbContext.Database.GetAppliedMigrations();
            return migrations?.LastOrDefault() ?? "Inicial"; 
        }
    }
}
