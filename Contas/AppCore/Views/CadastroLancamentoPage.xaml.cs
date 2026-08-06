using Contas.AppCore.ViewModels;
using Core.Model;

namespace Contas.AppCore.Views;

public partial class CadastroLancamentoPage : BaseView
{ 
	public CadastroLancamentoPage(Lancamento lancamento= null) : base(lancamento)
	{
		InitializeComponent();
		BindingContext = new CadastroLancamentoViewModel();
	}

    private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {
		//DataEntry.Focus();
    }
}