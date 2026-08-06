using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Contas.AppCore.Controles;

public partial class AppEntry : ContentView
{
    public Entry EntryTextoProtegido => EntryTexto;


    public static readonly BindableProperty TextoProperty =
        BindableProperty.Create(nameof(Texto), typeof(string), typeof(AppEntry), defaultBindingMode: BindingMode.TwoWay);


    public string Texto
    {
        get => (string)GetValue(TextoProperty);
        set
        {
            SetValue(TextoProperty, value);
        }
    }

    public static readonly BindableProperty LabelTextoProperty =
        BindableProperty.Create(nameof(LabelTexto), typeof(string), typeof(AppEntry));

    public string LabelTexto
    {
        get => (string)GetValue(LabelTextoProperty);
        set => SetValue(LabelTextoProperty, value);
    }


    public static readonly BindableProperty IconClearEnabledProperty =
        BindableProperty.Create(nameof(IconClearEnabled), typeof(bool), typeof(AppEntry));

    public bool IconClearEnabled
    {
        get => (bool)GetValue(IconClearEnabledProperty);
        set => SetValue(IconClearEnabledProperty, value);
    }


    public static readonly BindableProperty InputEnabledProperty =
        BindableProperty.Create(nameof(InputEnabled), typeof(bool), typeof(AppEntry));

    public bool InputEnabled
    {
        get => (bool)GetValue(InputEnabledProperty);
        set => SetValue(InputEnabledProperty, value);
    }

    public static readonly BindableProperty TextColorProperty =
        BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(AppEntry));

    public Color TextColor
    {
        get => (Color)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }
    


    public AppEntry()
    {
        InitializeComponent();
        IconClearEnabled = false;
    }


    protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == nameof(Texto))
        {
            if (string.IsNullOrEmpty(Texto))
            {
                FadeOutLabelText();
                IconClear.IsVisible = false;
            }
            else
            {
                LabelFadeIn();
                IconClear.IsVisible = true && IconClearEnabled;
            }
        }
    }

    private Easing TextFadeIn => Easing.SpringIn;
    private Easing TextFadeOut => Easing.SpringOut;

    private void Entry_Focused(object sender, FocusEventArgs e)
    {
        LabelFadeIn();
    }
    private void Entry_Unfocused(object sender, FocusEventArgs e)
    {
        FadeOutLabelText();
    }

    private void LabelFadeIn()
    {
        LabelText.AbortAnimation("FontSizeAnimation");
        var animation = new Animation(v => LabelText.FontSize = v, LabelText.FontSize, 9);
        animation.Commit(this, "FontSizeAnimation", length: 200, easing: TextFadeIn);
    }


    private void FadeOutLabelText()
    {
        if (string.IsNullOrEmpty(Texto))
        {
            LabelText.AbortAnimation("FontSizeAnimation");
            var animation = new Animation(v => LabelText.FontSize = v, LabelText.FontSize, 15);
            animation.Commit(this, "FontSizeAnimation", length: 200, easing: TextFadeOut);
        }
    }

    public static readonly BindableProperty CleanCommandProperty = BindableProperty.Create(nameof(CleanCommand), typeof(ICommand), typeof(AppEntry));
    public ICommand CleanCommand
    {
        get => (ICommand)GetValue(CleanCommandProperty);
        set => SetValue(CleanCommandProperty, value);
    }

    public static readonly BindableProperty TextChangedProperty = BindableProperty.Create(nameof(TextChanged), typeof(ICommand), typeof(AppEntry));
    public ICommand TextChanged
    {
        get => (ICommand)GetValue(TextChangedProperty);
        set => SetValue(TextChangedProperty, value);
    }

    private void LimpeDados(object sender, TappedEventArgs e)
    {
        Texto = string.Empty;
        if (CleanCommand?.CanExecute(null) ?? false)
        {
            CleanCommand.Execute(null);
        }
    }

    private void EntryTexto_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (TextChanged?.CanExecute(e.NewTextValue) ?? false)
        {
            TextChanged.Execute(e.NewTextValue);
        }
    }

}