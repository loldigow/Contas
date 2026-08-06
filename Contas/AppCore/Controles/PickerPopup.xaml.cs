using CommunityToolkit.Mvvm.Input;

namespace Contas.AppCore.Controles;

public partial class PickerPopup : Mopups.Pages.PopupPage
{
    private string _titulo;
    public string Titulo
    {
        get { return _titulo; }
        set
        {
            _titulo = value;
            LabelDefaultTitulo.Text = value;
        }
    }

    public string DisplayMember { get; set; }

    Func<object, Task<List<object>>> _filtroDelegate;
    public Func<object, Task<List<object>>> FiltroDelegate
    {
        get => _filtroDelegate;
        set
        {
            _filtroDelegate = value;
            if (_filtroDelegate != null)
            {
                ApliqueFiltros();
            }
        }
    }

    public List<object> Elementos { get; set; }


    public PickerPopup()
	{
        InitializeComponent();
        BotaoSearch.Command = new AsyncRelayCommand(ApliqueFiltros);
        BackgroundColor = Color.FromRgba(0, 0, 0, 150);
        //InputDescricao.CleanCommand = new AsyncRelayCommand(ApliqueFiltros);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        NavigationPage.SetHasNavigationBar(this, false);
    }

    private async Task ApliqueFiltros()
    {
        var elementos = await FiltroDelegate(InputDescricao.Texto);
        var ElementosPickerViewModel = new List<ElementoPickerViewModel>();

        if (elementos?.Any() ?? false)
        {
            foreach (var elemento in elementos)
            {

                if (elemento.GetType().IsEnum)
                {
                    var enumerador = elemento as Enum;

                    var descricaoEnum = enumerador.ObtenhaDescricao();
                    ElementosPickerViewModel.Add(new ElementoPickerViewModel(elemento)
                    {
                        Elemento = elemento,
                        DescricaoElemento = descricaoEnum ?? string.Empty
                    });
                }
                else if (!string.IsNullOrEmpty(DisplayMember))
                {
                    var descricaoElemento = DisplayMember != null
                    ? elemento.GetType().GetProperty(DisplayMember)?.GetValue(elemento)?.ToString()
                    : elemento.GetType().ToString();

                    ElementosPickerViewModel.Add(new ElementoPickerViewModel(elemento)
                    {
                        Elemento = elemento,
                        DescricaoElemento = descricaoElemento ?? string.Empty
                    });
                }
                else
                {
                    ElementosPickerViewModel.Add(new ElementoPickerViewModel(elemento)
                    {
                        Elemento = elemento,
                        DescricaoElemento = elemento.ToString() ?? string.Empty
                    });
                }
            }
            CollectionViewElementos.ItemsSource = ElementosPickerViewModel;
        }
    }
     

    public event EventHandler<EvenPickertArgs> AoSelecionarElemento;

    private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {
        await Mopups.Services.MopupService.Instance.PopAsync();
        if (e.Parameter is ElementoPickerViewModel elemento)
        {
            AoSelecionarElemento?.Invoke(this, new EvenPickertArgs()
            {
                Elemento = elemento.Elemento
            });
        }
    }

    private async void Botao_Tapped(object sender, EventArgs e)
    {
        await Mopups.Services.MopupService.Instance.PopAsync();
    }
}

public class EvenPickertArgs : EventArgs
{
    public object Elemento { get; set; }
}

public class ElementoPickerViewModel
{
    public ElementoPickerViewModel(object elemento)
    {
        Elemento = elemento;
    }
    public object Elemento { get; set; }
    public string DescricaoElemento { get; set; }
}
