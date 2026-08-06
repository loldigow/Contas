using Microsoft.EntityFrameworkCore;
using SQLiteDB.SQLiteModels;
using System.Data.Common;

namespace SQLiteDB.Repository
{ 
    public class BaseRepository<TEntity> where TEntity : SqlLiteModel
    {
        protected AppDBContext _db;
        public BaseRepository()
        {
            _db = new AppDBContext();
        }

        protected DbConnection DbConnection => _db.Database.GetDbConnection();
    }
}
