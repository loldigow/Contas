using Contas.AppCore.ViewModels;

namespace Contas.AppCore.Views;

public partial class SplashScreen : BaseView
{
	public SplashScreen()
	{
		InitializeComponent();
		BindingContext = new SplashScreenVewModel();
    }
}