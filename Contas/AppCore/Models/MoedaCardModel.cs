

namespace Contas.AppCore.Models
{
    public class MoedaCardModel
    {
        public string Nome { get; set; }
        public string SiglaMoeda { get; set; }
        public string Simbolo { get; set; }
        public bool CadastroCard { get; set; }
        public Command OnTap { get; set; }
    }

    public class MoedaCardTemplateSelector : DataTemplateSelector
    {
        public DataTemplate MoedaCard { get; set; }
        public DataTemplate CadastroCard { get; set; }

        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            if(item is MoedaCardModel moedaCardModel)
            {
                return moedaCardModel.CadastroCard ? CadastroCard : MoedaCard;
            }
            throw new AppExceptions.AppException("Template inválido");
        }
    }
}
