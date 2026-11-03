using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Contas.AppCore.Attributes;
using Contas.AppCore.Controles;
using Contas.AppCore.Models;
using Core.Enumeradores;
using Core.Interfaces.Repository;
using Core.Models;

namespace Contas.AppCore.ViewModels
{
    public partial class CadastroPerfilViewModel : BaseViewModel
    {
        [ObservableProperty]
        PerfilAppModel perfil;

        [Dependent]
        public IPerfilRepository perfilRepository { get; set; }

        [RelayCommand]
        async Task Voltar()
        {
            await Page.Navigation.PopAsync();
        }

        public async override Task OnAppearingAsync(object parametro)
        {
            var perfil = await perfilRepository.GetPerfilAsync() ?? new Perfil();
            Perfil = new PerfilAppModel()
            {
                Perfil = perfil,
                NomeUsuario = perfil.Nome
            };
        }

        [RelayCommand]
        async Task Salvar()
        {
            var loadingPopup = new LoadingPage();
            try
            {
                await loadingPopup.Show();
                var novoPerfil = new Perfil()
                {
                    ID = Perfil.Perfil?.ID,
                    Nome = Perfil.NomeUsuario
                };

                await perfilRepository.SaveAsync(novoPerfil);
                await AppPopupPage.ShowSucesso("Sucesso", "Baixa realizada");
            }
            catch (Exception e)
            {
                await AppPopupPage.ShowErro("Erro", e.Message);
            }
            finally
            {
                await loadingPopup.Close();
            }
        }
    }
}
