using Core.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Contas.AppCore.Models
{
    public class LancamentoCardAppModel
    {
        public Lancamento Lancamento { get; set; }
        public Color CorLancamento { get; set; }
        public string Simbolo { get; set; }
        public decimal Valor { get; set; }

    }
}
