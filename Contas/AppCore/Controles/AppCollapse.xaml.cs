namespace Contas.AppCore.Controles;

public partial class AppCollapse : ContentView
{
    public bool IsExpanded
    {
        get { return (bool)GetValue(IsExpandedProperty); }
        set { SetValue(IsExpandedProperty, value); }
    }
    public static readonly BindableProperty IsExpandedProperty =
        BindableProperty.Create(nameof(IsExpanded), typeof(bool), typeof(AppCollapse), false);

    public View Head
    {
        get { return (View)headerPanel.Children.FirstOrDefault(); }
        set { headerPanel.Add(value);  }
    }
     
    private bool _isAnimating;

    public View Body
    {
        get { return (View)bodyPanel.Children.FirstOrDefault(); }
        set {
            bodyPanel.Add(value);
        }
    }

  

    public AppCollapse()
    {
        InitializeComponent();
        IsExpanded = true;
    }


    private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {
        if (_isAnimating)
            return;

        _isAnimating = true;

        try
        {
            IsExpanded = !IsExpanded;

            FontAwesomeIconCollapse.Icon =
                IsExpanded
                    ? IconFont.ChevronUp
                    : IconFont.ChevronDown;

            if (IsExpanded)
            {
                bodyPanel.IsVisible = true;
                bodyPanel.Opacity = 0;

                bodyPanel.HeightRequest = -1;

                await bodyPanel.Dispatcher.DispatchAsync(
                    () => Task.CompletedTask);

                var targetHeight = bodyPanel.Measure(
                    bodyPanel.Width > 0
                        ? bodyPanel.Width
                        : Width,
                    double.PositiveInfinity).Height;

                bodyPanel.HeightRequest = 0;

                await Task.WhenAll(
                    AnimateHeightAsync(bodyPanel, targetHeight, 200),
                    bodyPanel.FadeToAsync(1, 200, Easing.SpringOut));

                bodyPanel.HeightRequest = -1;
            }
            else
            {
                var currentHeight = bodyPanel.Height;

                if (currentHeight <= 0)
                    currentHeight = bodyPanel.Measure(
                        bodyPanel.Width,
                        double.PositiveInfinity).Height;

                bodyPanel.HeightRequest = currentHeight;

                await Task.WhenAll(
                    AnimateHeightAsync(bodyPanel, 0, 200),
                    bodyPanel.FadeToAsync(0, 200, Easing.SpringIn));

                bodyPanel.IsVisible = false;
                bodyPanel.HeightRequest = -1;
                bodyPanel.Opacity = 1;
            }
        }
        finally
        {
            _isAnimating = false;
        }
    }

    private Task AnimateHeightAsync(
        VisualElement view,
        double targetHeight,
        uint duration)
    {
        var tcs = new TaskCompletionSource();

        var animation = new Animation(
            value => view.HeightRequest = value,
            view.HeightRequest >= 0 ? view.HeightRequest : view.Height,
            targetHeight,
            Easing.CubicInOut);

        animation.Commit(
            view,
            "CollapseHeight",
            rate: 16,
            length: duration,
            finished: (_, _) => tcs.TrySetResult());

        return tcs.Task;
    }
}