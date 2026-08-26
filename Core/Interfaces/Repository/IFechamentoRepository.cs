using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.Repository
{
    public interface IFechamentoRepository
    {
        Task<Baixa> ObtenhaFechamentoDoUltimoMes(string moeda, int mes, int ano);
    }
}
