using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design; 
using NewSqlLiteDB;

namespace Migration
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<SqlLiteDBContext>
    {
        public SqlLiteDBContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<SqlLiteDBContext>();

            var databasePath = Path.Combine(
               Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
               "applicacao.db");

            options.UseSqlite($"Data Source={databasePath}");

            return new SqlLiteDBContext(options.Options);
        }
    }
}
 