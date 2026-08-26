using Core.Models;

namespace Core.Interfaces.Services
{
    public interface IRelatorioMesService
    {
        Task<RelatorioDoMes> ObtenhaRelatorioDoMes(string idMoeda, int mes, int ano);
    }
}
