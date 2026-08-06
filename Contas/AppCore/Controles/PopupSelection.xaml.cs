using System.Windows.Input;

namespace Contas.AppCore.Controles;

public partial class PopupSelection : Mopups.Pages.PopupPage
{
    TaskCompletionSource<object> _taskCompletionSource;
    public PopupSelection(string titulo, string mensagem, List<Opcao> opcoes)
    {
        InitializeComponent();
        _taskCompletionSource = new TaskCompletionSource<object>();
        LabelDefaultTitulo.Text = titulo;
        LabelDefaultMensagem.Text = mensagem;
        opcoes.ForEach(o => o.Commando = new Command(async () =>
        { 
            await Mopups.Services.MopupService.Instance.PopAsync();
            _taskCompletionSource.SetResult(o.OpcaoPorperty);
        }));
        var teste = new List<Opcao>(opcoes)
        {
            new Opcao()
            {
                Decricao = "Fechar",
                CorBotao = Color.FromArgb("#7A2101"),
                Commando = new Command(async () =>
                {
                    await Mopups.Services.MopupService.Instance.PopAsync();
                    _taskCompletionSource.SetResult(null);
                })
            }
        };
        Opcoes = teste;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        NavigationPage.SetHasNavigationBar(this, false);
    }


    public static readonly BindableProperty OpcoesProperty = BindableProperty.Create(nameof(Opcoes), typeof(List<Opcao>), typeof(PopupSelection));
    public List<Opcao> Opcoes
    {
        get { return (List<Opcao>)GetValue(OpcoesProperty); }
        set { SetValue(OpcoesProperty, value); }
    }
    public static async Task Select(string titulo, string mensagem)
    {

        var popup = new PopupSelection(titulo, mensagem, new List<Opcao>());
        await Mopups.Services.MopupService.Instance.PushAsync(popup);
    }
    public static async Task<T?> Select<T>(string titulo, string mensagem) where T : struct, Enum
    {
        var opcoes = Enum.GetValues(typeof(T));
        var listaDeOpcoes = new List<Opcao>();
        foreach (var opcao in opcoes)
        {
            listaDeOpcoes.Add(new Opcao()
            {
                Decricao = opcao.GetEnumDescription(),
                OpcaoPorperty = opcao
            });
        }
        var popup = new PopupSelection(titulo, mensagem, listaDeOpcoes);
        await Mopups.Services.MopupService.Instance.PushAsync(popup);
        var popupResult = await popup._taskCompletionSource.Task;
        if (popupResult != null)
        {
            return (T)popupResult;
        }
        return null;
    }
}

public class Opcao
{
    public object OpcaoPorperty { get; set; }
    public string Decricao { get; set; }
    public Color CorBotao { get; set; } = Color.FromRgba("#1E1E1E");
    public ICommand Commando { get; set; }
}
