using Core.Enumeradores;

namespace Core.Model
{
    public class Lancamento
    {
        public string          ID { get; set; }
        public string?         CommandoID { get; set; }
        public string?         MoedaID { get; set; }
        public string          Nome { get; set; }
        public string          Descricao { get; set; }
        public decimal         Valor { get; set; }
        public decimal         ValorBaixa { get; set; }
        public DateTime        Data { get; set; }
        public bool            Baixado { get; set; }
        public TipoDeContaEnum TipoLancamento { get; set; }
    }
}
