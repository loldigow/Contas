using Contas.AppCore.ViewModels;
using Contas.AppCore.Views;

namespace Contas
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }
        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            ServiceProvider = serviceProvider;
            var splash = new SplashScreen();
            App.Current.MainPage = splash;
            var viewModel = splash.BindingContext as SplashScreenVewModel;
            viewModel.CarregueAplicacao();
        } 
    }
}