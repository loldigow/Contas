using Core.Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace NewSqlLiteDB
{
    internal class SqlLiteDbContextTransaction : IDbContextTransaction
    {
        private Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction dbContextTransaction;

        internal System.Data.Common.DbTransaction Transaction { get; set; }

        public SqlLiteDbContextTransaction(Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction dbContextTransaction)
        {
            this.dbContextTransaction = dbContextTransaction;
        }

        public Guid TransactionId => throw new NotImplementedException();

        public void Commit()
        {
            throw new NotImplementedException();
        }

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public void Rollback()
        {
            throw new NotImplementedException();
        }

        public Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
