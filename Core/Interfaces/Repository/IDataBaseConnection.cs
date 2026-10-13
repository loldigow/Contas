using System.Data;

namespace Core.Interfaces.Repository
{
    public interface IBancoRepository
    {
        string ObtenhaVersao();
        Task CarregueMigrationAsync();

        string ExportarBancoDeDados();
    }
}
