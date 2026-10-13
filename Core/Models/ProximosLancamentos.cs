using Core.Enumeradores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class ProximosLancamentos
    {
        public string Id { get; set; }
        public DateTime DataLancamento { get; set; }
        public TipoDeContaEnum TipoDeConta { get; set; }
        public string Nome { get; set; }
        public decimal Valor { get; set; }
        public string Simbolo { get; set; }
        public bool Baixado { get; set; }
    }
}
