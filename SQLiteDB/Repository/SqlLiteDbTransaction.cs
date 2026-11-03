using Core.Interfaces.Repository;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Data.Common;

namespace SQLiteDB.Repository
{
    public class SqlLiteDbTransaction : IDBTransaction
    {
        private AppDBContext _db; 
        public SqlLiteDbTransaction()
        {
            _db = new AppDBContext(); 
        }

        public DatabaseFacade Database => _db.Database;

        private RelationalTransaction _transaction;

        public IDbTransaction BeginTransaction()
        {
            if (_db.Database.BeginTransaction() is RelationalTransaction rTransaction)
            {
                _transaction = rTransaction;
                return rTransaction.GetDbTransaction();

            }
            throw new Exception("Nao é possivel criar um Transaction");
        }

        public void Commit()
        {
            _transaction.Commit();
        }

        public void Dispose()
        {
            if (_transaction != null)
            {

                _transaction.GetDbTransaction()
                            .Connection
                            .Close();
            }
        }

        public void Rollback()
        {
            _transaction.Commit();
        }
    }
}
