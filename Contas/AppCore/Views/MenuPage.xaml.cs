using Contas.AppCore.ViewModels;

namespace Contas.AppCore.Views;

public partial class MenuPage : BaseView
{
	public MenuPage()
	{
		InitializeComponent();
		this.BindingContext = new MenuPageViewModel();
	}
}