using CommunityToolkit.Mvvm.Input;
using Contas.AppCore.Attributes;
using Core.Interfaces.Repository;
using Core.Interfaces.Services;

namespace Contas.AppCore.ViewModels
{
    public partial class ConfiguracoesViewModel : BaseViewModel
    {
        [Dependent]
        IDBManager _bancoRepository { get; set; }

        [RelayCommand]
        async Task ExportarBancoDeDados()
        {
            var caminho = _bancoRepository.ExportarBancoDeDados();
            await Share.RequestAsync(new ShareFileRequest
            {
                Title = "Backup do banco de dados local",
                File = new ShareFile(caminho)
            });
        }

        [RelayCommand]
        async Task ImportaBanco()
        {
            var result = await FilePicker.PickAsync(new PickOptions()
            {
                PickerTitle = "Selecione o banco."
            });

            if(result != null)
            {
                //Configurar futuramente para importar o banco de dados selecionado
            }
        }

        [RelayCommand]
        async Task Voltar()
        {
            await Page.Navigation.PopAsync();
        }
    }
}
