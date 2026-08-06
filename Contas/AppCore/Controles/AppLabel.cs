namespace Contas.AppCore.Controles
{
    public class AppLabel : Label
    {
        public AppLabel()
        {
            this.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#FFFFFF"), Color.FromArgb("#FFFFFF"));
        }
    }
}
