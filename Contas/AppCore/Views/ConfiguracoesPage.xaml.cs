using Contas.AppCore.ViewModels;

namespace Contas.AppCore.Views;

public partial class ConfiguracoesPage : BaseView
{
	public ConfiguracoesPage()
	{
		InitializeComponent();
		BindingContext = new ConfiguracoesViewModel();
    }
}