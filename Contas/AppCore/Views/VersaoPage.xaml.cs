using Contas.AppCore.ViewModels;

namespace Contas.AppCore.Views;

public partial class VersaoPage : BaseView
{
	public VersaoPage()
	{
		InitializeComponent();
		BindingContext = new VersaoViewModel();
	}
}