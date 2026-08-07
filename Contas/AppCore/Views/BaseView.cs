using Contas.AppCore.ViewModels;

namespace Contas.AppCore.Views
{
    public partial class BaseView : ContentPage
    {
        public EventHandler<EventArgs> PageClosed;
        protected object Parametros { get; set; }
        public BaseView(object parametro = null)
        {
            this.SetAppThemeColor(BackgroundColorProperty, Color.FromArgb("#1e1e1e"), Color.FromArgb("#1c1c1c"));
            Parametros = parametro;
        }
         

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
            if (BindingContext is BaseViewModel viewModel)
            {
                viewModel.Page = this;
                viewModel.OnAppearingAsync(Parametros);
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            PageClosed?.Invoke(this, new EventArgs());
        }
    }

     
}
