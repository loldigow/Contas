using Core.Models;

namespace Core.Interfaces.Services
{
    public interface IRelatorioMesService
    {
        Task<RelatorioDoMes> ObtenhaRelatorioDoMes(int mes, int ano);
    }
}
