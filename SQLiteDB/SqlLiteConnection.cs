using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace SQLiteDB.Repository
{
    internal class SqlLiteConnection : IDbConnection
    {
        private AppDBContext appDBContext;
        public SqlLiteConnection()
        {
            appDBContext = new AppDBContext();
        }

        public string ConnectionString 
        {
            get => appDBContext.CaminhoBanco; 
            set => appDBContext.CaminhoBanco = value; 
        }

        public int ConnectionTimeout => appDBContext.Database.GetCommandTimeout() ?? 0;

        public string Database => ConnectionString;

        public ConnectionState State => appDBContext.Database.GetDbConnection().State;

        public IDbTransaction BeginTransaction()
        {
            throw new NotImplementedException();
        }

        public IDbTransaction BeginTransaction(IsolationLevel il)
        {
            throw new NotImplementedException();
        }

        public void ChangeDatabase(string databaseName)
        {
            throw new NotImplementedException();
        }

        public void Close()
        {
            throw new NotImplementedException();
        }

        public IDbCommand CreateCommand()
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public void Open()
        {
            throw new NotImplementedException();
        }
    }
}
