using Contas.AppCore.ViewModels;

namespace Contas.AppCore.Views;

public partial class CadastroPerfilPage : BaseView
{
	public CadastroPerfilPage()
	{
		InitializeComponent();
		BindingContext = new CadastroPerfilViewModel();
	}
}