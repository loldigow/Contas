using Core.Enumeradores;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using SQLiteDB.SQLiteModels;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace SQLiteDB
{
    public class AppDBContext : DbContext
    { 

        public AppDBContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            var folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData); 
            var caminhoBanco = Path.Combine(folderPath, "applicacao.db"); 
            Console.WriteLine(caminhoBanco);
            optionsBuilder.UseSqlite($"Filename={caminhoBanco}"); 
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
                if( tableAttr == null)
                {
                    throw new Exception($"A classe {type.Name} não possui o atributo [Table] definido.");
                }

                builder.ToTable(tableAttr.Name);
            }

            base.OnModelCreating(modelBuilder);
        } 
    }
}
