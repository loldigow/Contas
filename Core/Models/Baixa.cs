namespace Core.Models
{
    public class Baixa
    {
        public string Id { get; set; }
        public string IdMoeda { get; set; }
        public int Dia { get; set; }
        public int Mes { get; set; }
        public int Ano { get; set; }

        public decimal ValorEsperado { get; set; }
        public decimal ValorReal { get; set; }


    }
}
