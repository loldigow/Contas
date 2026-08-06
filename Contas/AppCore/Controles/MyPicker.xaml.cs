using System.Windows.Input;

namespace Contas.AppCore.Controles;

public partial class MyPicker : ContentView
{
    private PickerPopup _popupSelecao;
    public static readonly BindableProperty LabelTextoProperty = BindableProperty.Create(nameof(LabelTexto), typeof(string), typeof(MyPicker), propertyChanged: static (elemento, old, newValue) =>
    {
        if (elemento is MyPicker picker && newValue is string display)
        {
            picker._popupSelecao.Titulo = display;
        }
    });


    public string LabelTexto
    {
        get => (string)GetValue(LabelTextoProperty);
        set => SetValue(LabelTextoProperty, value);
    }

    public static readonly BindableProperty DisplayMebmerProperty = BindableProperty.Create(nameof(DisplayMebmer), typeof(string), typeof(MyPicker), propertyChanged: (elemento, oldValue, newValue) =>
    {
        if (elemento is MyPicker picker && newValue is string display)
        {
            picker._popupSelecao.DisplayMember = display;
        }
    });
    public string DisplayMebmer
    {
        get => (string)GetValue(DisplayMebmerProperty);
        set
        {
            SetValue(DisplayMebmerProperty, value);
        }
    }


    public static readonly BindableProperty FilterCommandProperty =
    BindableProperty.Create(
        nameof(FilterCommand),
        typeof(Func<object, Task<List<object>>>),
        typeof(MyPicker),
        propertyChanged: static (elemento, oldValue, newValue) =>
        {
            if (elemento is MyPicker picker && newValue is Func<object, Task<List<object>>> filtroDelegade)
            {
                picker._popupSelecao.FiltroDelegate = filtroDelegade; // usa ?. caso ainda não esteja instanciado
            }
        });

    public Func<object, Task<List<object>>> FilterCommand
    {
        get => (Func<object, Task<List<object>>>)GetValue(FilterCommandProperty);
        set => SetValue(FilterCommandProperty, value);
    }




    public static readonly BindableProperty MyPickerEnabledProperty =
    BindableProperty.Create(nameof(MyPickerEnabled), typeof(bool), typeof(MyPicker));

    public bool MyPickerEnabled
    {
        get => (bool)GetValue(MyPickerEnabledProperty);
        set => SetValue(MyPickerEnabledProperty, value);
    }





    public static readonly BindableProperty OnItemChangedProperty = BindableProperty.Create(nameof(DisplayMebmer), typeof(ICommand), typeof(MyPicker));
    public ICommand OnItemChanged
    {
        get => (ICommand)GetValue(OnItemChangedProperty);
        set
        {
            SetValue(OnItemChangedProperty, value);
        }
    }








    public static readonly BindableProperty ValorProperty =
        BindableProperty.Create(nameof(Valor), typeof(object), typeof(MyPicker), defaultBindingMode: BindingMode.TwoWay, propertyChanging: (e, f, g) =>
        {
            if (e is MyPicker picker)
            {
                var elemento = g;

                if (elemento is null)
                {
                    picker.EntryTexto.Text = string.Empty;
                    if (picker.OnItemChanged?.CanExecute(null) ?? false)
                    {
                        picker.OnItemChanged.Execute(null);
                    }
                    return;
                }

                if (elemento.GetType().IsEnum)
                {
                    var enumerador = elemento as Enum;
                    picker.EntryTexto.Text = enumerador.ObtenhaDescricao();
                    if (picker.OnItemChanged?.CanExecute(enumerador) ?? false)
                    {
                        picker.OnItemChanged.Execute(elemento);
                    }
                }
                else if (!string.IsNullOrEmpty(picker.DisplayMebmer))
                {
                    var tipo = elemento.GetType();
                    var propriedade = tipo.GetProperty(picker.DisplayMebmer);
                    var valor = propriedade?.GetValue(elemento);
                    picker.EntryTexto.Text = valor?.ToString() ?? string.Empty;
                    if (picker.OnItemChanged?.CanExecute(elemento) ?? false)
                    {
                        picker.OnItemChanged.Execute(elemento);
                    }
                }
                else
                {
                    picker.EntryTexto.Text = elemento.ToString(); // fallback
                    if (picker.OnItemChanged?.CanExecute(elemento) ?? false)
                    {
                        picker.OnItemChanged.Execute(elemento);
                    }
                }
            }
        });

    public void LabelFadeIn()
    {
        LabelText.AbortAnimation("FontSizeAnimation");
        var animation = new Animation(v => LabelText.FontSize = v, LabelText.FontSize, 9);
        animation.Commit(this, "FontSizeAnimation", length: 200, easing: TextFadeIn);
    }


    private void FadeOutLabelText()
    {
        if (string.IsNullOrEmpty(EntryTexto.Text))
        {
            LabelText.AbortAnimation("FontSizeAnimation");
            var animation = new Animation(v => LabelText.FontSize = v, LabelText.FontSize, 15);
            animation.Commit(this, "FontSizeAnimation", length: 200, easing: TextFadeOut);
        }
    }

    public object Valor
    {
        get => GetValue(ValorProperty);
        set => SetValue(ValorProperty, value);
    }

    private Easing TextFadeIn => Easing.SpringIn;
    private Easing TextFadeOut => Easing.SpringOut;
    public MyPicker()
	{
		InitializeComponent();
        _popupSelecao = new PickerPopup();
        _popupSelecao.AoSelecionarElemento += _popupSelecao_AoSelecionarElemento;
    }

    private void _popupSelecao_AoSelecionarElemento(object? sender, EvenPickertArgs e)
    {
        Valor = e.Elemento;
    }

    private async void AbraOpcoes(object sender, TappedEventArgs e)
    {
        if (MyPickerEnabled)
        {
            Mopups.Services.MopupService.Instance.PushAsync(_popupSelecao); 
        }
    }




    private void LimpeDados(object sender, TappedEventArgs e)
    {
        Valor = null;
    }

    private void EntryTexto_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.NewTextValue))
        {
            LabelFadeIn();
        }
        else
        {
            FadeOutLabelText();
        }
    }
}