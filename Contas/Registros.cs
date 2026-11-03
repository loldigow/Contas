using Core.Interfaces.Repository;
using Core.Interfaces.Services;
using Core.Services;
using NewSqlLiteDB;
using Microsoft.EntityFrameworkCore;


#if ANDROID
using Microsoft.Maui.Handlers;
using Android.Content.Res; 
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
            var caminhoBanco = Path.Combine( Environment.GetFolderPath( Environment.SpecialFolder.LocalApplicationData), "applicacao.db");

            var connectionString = $"Data Source={caminhoBanco}";

            app.Services.AddDbContext<SqlLiteDBContext>(options =>
                options.UseSqlite(connectionString));

            app.Services.AddScoped<IDbContext>(sp =>
                sp.GetRequiredService<SqlLiteDBContext>());

            //app.Services.AddDbContext<SqlLiteDBContext>(options =>
            //    options.UseSqlite(
            //        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "applicacao.db")));

            //app.Services.AddScoped<IDbContext>(sp => sp.GetRequiredService<SqlLiteDBContext>());

            app.Services.AddScoped<IFechamentoRepository, NewSqlLiteDB.Repository.FechamentoRepository>();
            app.Services.AddScoped<ILancamentoRepository, NewSqlLiteDB.Repository.LancamentoRepository>();
            app.Services.AddScoped<IMoedasRepository, NewSqlLiteDB.Repository.MoedasRepository>();
            app.Services.AddScoped<IProximosLancamentosRepository, NewSqlLiteDB.Repository.ProximosLancamentosRepository>();
            app.Services.AddScoped<IPerfilRepository, NewSqlLiteDB.Repository.PerfilRepository>();
            //Scoped aqui?
           // app.Services.AddTransient<IDBTransaction, SqlLiteDbTransaction>(); 
        }
        private static void RegistreServices(MauiAppBuilder? app)
        {
            app.Services.AddScoped< IDBManager, NewSqlLiteDB.Repository.SqlLiteDbManager>();
            app.Services.AddScoped<ICadastroLancamentoService, CadastroLancamentoService>();
            app.Services.AddScoped<IRelatorioMesService, RelatorioMesService>();
            app.Services.AddScoped<IMoedaService, MoedaService>();
        }
    }
}
