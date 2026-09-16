using Contas.AppCore.ViewModels;

namespace Contas.AppCore.Views;

public partial class MoedasPage : BaseView
{
	public MoedasPage()
	{
		InitializeComponent();
		BindingContext = new MoedasViewModel();
	}
}