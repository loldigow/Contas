using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces.Services
{
    public interface IDBManager
    {
        Task CarregueMigrationAsync();
        string ExportarBancoDeDados();
        string ObtenhaVersao();
    }
}
