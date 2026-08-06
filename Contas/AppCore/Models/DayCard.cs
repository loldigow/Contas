using Core.Model;

namespace Contas.AppCore.Models
{
    public class CardSection : List<DayCard>
    {
        public string Dia { get; set; }
        public decimal TotalDoDia { get; set; }
        public CardSection(string dia, List<DayCard> cards) : base(cards)
        {
            Dia = dia; 
        } 
    }

    public class DayCard
    { 
        public decimal Valor { get; set;  }
        public string Direcao { get; set;  }
        public string Nome { get; set;  }
        public string Descricao { get; set;  }
        public Color Cor { get; set; }
        public Lancamento Lancamento { get; set; }
    }
}
