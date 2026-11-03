using CommunityToolkit.Mvvm.ComponentModel;
using Contas.AppCore.AppExceptions;
using Contas.AppCore.Attributes;
using Contas.AppCore.Controles;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Contas.AppCore.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        bool carregando;

        public Page Page { get; set;  }

        private readonly IServiceScope _scope;

        public BaseViewModel()
        {
            var scopeService = App.ServiceProvider.GetRequiredService<IServiceScopeFactory>();
            _scope = scopeService.CreateScope();

            var tipo = this.GetType();
            var propriedades = tipo.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                                   .Where(p => p.CanRead && p.CanWrite && p.GetCustomAttribute<DependentAttribute>() != null);
            foreach (var prop in propriedades)
            {
                if (prop.SetMethod == null || prop.GetMethod == null)
                {
                    throw new AppException($"Propriedade {prop.Name} deve ter get e set methods");
                } 

                var service = _scope.ServiceProvider.GetService(prop.PropertyType);
                if (service == null)
                {
                    AppPopupPage.ShowErro("Erro", $"Serviço {prop.Name} não registrado");
                    return;
                }
                prop.SetValue(this, service);
            }
        } 

        public virtual Task OnAppearingAsync(object parametro)
        {
            return Task.CompletedTask;
        } 
    }
}
