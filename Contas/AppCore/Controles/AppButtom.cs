using System;
using System.Collections.Generic;
using System.Text;

namespace Contas.AppCore.Controles
{
    public class AppButtom : Button
    {
        public AppButtom()
        {
            this.SetAppThemeColor(BackgroundColorProperty, Color.FromArgb("#171717"), Color.FromArgb("#171717"));
            this.SetAppThemeColor(TextColorProperty, Color.FromArgb("#FFFFFF"), Color.FromArgb("#FFFFFF"));
            HeightRequest = 45;
             
        }
    }
}
