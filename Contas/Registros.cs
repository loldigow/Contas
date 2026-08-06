using Core.Interfaces.Repository;
using Core.Interfaces.Services;
using Core.Services;
using Microsoft.Maui.Handlers;
using SQLiteDB.Repository;
#if ANDROID
using Android.Content.Res;
using Microsoft.Maui.Platform;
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
            return app;
        }

        private static void RegistreRepositorios(MauiAppBuilder? app)
        {
            app.Services.AddSingleton<IBancoRepository, BancoRepository>();
            app.Services.AddSingleton<IFechamentoRepository, FechamentoRepository>();
            app.Services.AddSingleton<ILancamentoRepository, LancamentoRepository>();
        }
        private static void RegistreServices(MauiAppBuilder? app)
        {
            app.Services.AddSingleton<ICadastroLancamentoService, CadastroLancamentoService>();
            app.Services.AddSingleton<IRelatorioMesService, RelatorioMesService>();
        }
    }
}
