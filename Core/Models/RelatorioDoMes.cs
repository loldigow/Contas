using Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class RelatorioDoMes
    {
        public decimal AcumuladoDoUltimoMes { get; set; }
        public Baixa? BaixaDoMes { get; set; }
        public List<Lancamento> Lancamentos { get; set; }
    }
}
