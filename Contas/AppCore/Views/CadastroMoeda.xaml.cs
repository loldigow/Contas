using CommunityToolkit.Mvvm.ComponentModel;
using Contas.AppCore.ViewModels;

namespace Contas.AppCore.Views;

public partial class CadastroMoeda : BaseView
{

	public CadastroMoeda()
	{
		InitializeComponent();
		BindingContext = new CadastroMoedaViewModel();
	}
}