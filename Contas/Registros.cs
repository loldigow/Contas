using Core.Interfaces.Repository;
using Core.Interfaces.Services;
using Core.Services;
using SQLiteDB.Repository;
#if ANDROID
using Microsoft.Maui.Handlers;
using Android.Content.Res;
using Microsoft.Maui.Platform;
#endif

#if IOS
using UIKit;
#endif

namespace Contas
{
    public static class Registros
    {
        public static MauiAppBuilder Registre(this MauiAppBuilder? app)
        {
            RegistreServices(app);
            RegistreRepositorios(app);
            return app;
        }

        public static MauiAppBuilder RegistreHandlers(this MauiAppBuilder? app)
        {
#if ANDROID  
            EntryHandler.Mapper.AppendToMapping("UnderlineColor", (handler, view) =>
            {
                handler.PlatformView.BackgroundTintList =
                    ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
            });
            EntryHandler.Mapper.AppendToMapping("CursorColor", (handler, view) =>
            {
                handler.PlatformView.TextCursorDrawable?.SetTint(Android.Graphics.Color.White);
            });
#endif

#if IOS15_0_OR_GREATER
//Microsoft.Maui.Handlers.PageHandler.Mapper.AppendToMapping(nameof(ContentPage), (handler, view) =>
//{
//    if (view is ContentPage)
//    {
//        handler.PlatformView.AdditionalSafeAreaInsets = new UIKit.UIEdgeInsets(0, 0, 0, 0);
//    }
//});
#endif
            return app;
        }

        private static void RegistreRepositorios(MauiAppBuilder? app)
        {
            app.Services.AddSingleton<IBancoRepository, BancoRepository>();
            app.Services.AddSingleton<IFechamentoRepository, FechamentoRepository>();
            app.Services.AddSingleton<ILancamentoRepository, LancamentoRepository>();
            app.Services.AddSingleton<IMoedasRepository, MoedasRepository>();
            app.Services.AddSingleton<IProximosLancamentosRepository, ProximosLancamentosRepository>();
            app.Services.AddSingleton<IPerfilRepository, PerfilRepository>();
        }
        private static void RegistreServices(MauiAppBuilder? app)
        {
            app.Services.AddSingleton<ICadastroLancamentoService, CadastroLancamentoService>();
            app.Services.AddSingleton<IRelatorioMesService, RelatorioMesService>();
        }
    }
}
