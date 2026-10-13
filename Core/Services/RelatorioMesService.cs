using Core.Interfaces.Repository;
using Core.Interfaces.Services;
using Core.Model;
using Core.Models;

namespace Core.Services
{
    public class RelatorioMesService : IRelatorioMesService
    {
        private readonly ILancamentoRepository _lancamentoRepository;
        private readonly IFechamentoRepository _fechamentoRepository;

        public RelatorioMesService(ILancamentoRepository lancamentoRepository, IFechamentoRepository fechamentoRepository)
        {
            _lancamentoRepository = lancamentoRepository;
            _fechamentoRepository = fechamentoRepository;
        }
        public async Task<RelatorioDoMes> ObtenhaRelatorioDoMes(string moeda, int mes, int ano)
        { 
                var lancamentosDoMes = await _lancamentoRepository.ObtenhaLancamentosDoMes(moeda,mes, ano);
                var ultimoMes = mes == 1 ? 12 : mes - 1;
                var fechamentoDoUltimoMes = await _fechamentoRepository.ObtenhaFechamentoDoUltimoMes(moeda, ultimoMes, ano);
                var relatorioDoMes = new RelatorioDoMes()
                {
                    AcumuladoDoUltimoMes = fechamentoDoUltimoMes?.ValorReal ?? 0,
                    Lancamentos = lancamentosDoMes,
                    BaixaDoMes = fechamentoDoUltimoMes
                };
                return relatorioDoMes; 
        }
    }
}
