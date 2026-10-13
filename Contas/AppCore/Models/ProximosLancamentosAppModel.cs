using Core.Model;
using System.Windows.Input;

namespace Contas.AppCore.Models
{
    public class ProximosLancamentosAppModel
    {
        public string IdLancamento { get; set; }

        public DateTime DataLancamento { get; set;  }
        public decimal  Valor { get; set; }
        public string   Simbolo { get; set;  }
        public string   Nome { get; set;  }
        public Color CorLancamento { get; set; }

        public ICommand AbraLancamento { get; set; }
    }
}
