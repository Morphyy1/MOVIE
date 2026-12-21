namespace MOVIE.Views;

public partial class SegmentedToggleView : ContentView
{
    public static readonly BindableProperty LeftTextProperty =
        BindableProperty.Create(nameof(LeftText), typeof(string), typeof(SegmentedToggleView), "Хочу посмотреть");

    public static readonly BindableProperty RightTextProperty =
        BindableProperty.Create(nameof(RightText), typeof(string), typeof(SegmentedToggleView), "Просмотрено");

    public static readonly BindableProperty SelectedIndexProperty =
        BindableProperty.Create(nameof(SelectedIndex), typeof(int), typeof(SegmentedToggleView), 0,
            propertyChanged: OnSelectedIndexChanged);

    public static readonly BindableProperty LeftCommandProperty =
        BindableProperty.Create(nameof(LeftCommand), typeof(System.Windows.Input.ICommand), typeof(SegmentedToggleView));

    public static readonly BindableProperty RightCommandProperty =
        BindableProperty.Create(nameof(RightCommand), typeof(System.Windows.Input.ICommand), typeof(SegmentedToggleView));

    public string LeftText
    {
        get => (string)GetValue(LeftTextProperty);
        set => SetValue(LeftTextProperty, value);
    }

    public string RightText
    {
        get => (string)GetValue(RightTextProperty);
        set => SetValue(RightTextProperty, value);
    }

    public int SelectedIndex
    {
        get => (int)GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public System.Windows.Input.ICommand? LeftCommand
    {
        get => (System.Windows.Input.ICommand?)GetValue(LeftCommandProperty);
        set => SetValue(LeftCommandProperty, value);
    }

    public System.Windows.Input.ICommand? RightCommand
    {
        get => (System.Windows.Input.ICommand?)GetValue(RightCommandProperty);
        set => SetValue(RightCommandProperty, value);
    }

    public event EventHandler<int>? SelectionChanged;

    public SegmentedToggleView()
    {
        InitializeComponent();
        ApplySelection();
    }

    private static void OnSelectedIndexChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var view = (SegmentedToggleView)bindable;
        view.ApplySelection();
        view.SelectionChanged?.Invoke(view, (int)newValue);
    }

    private void OnLeftTapped(object? sender, TappedEventArgs e)
    {
        SelectedIndex = 0;
        LeftCommand?.Execute(null);
    }

    private void OnRightTapped(object? sender, TappedEventArgs e)
    {
        SelectedIndex = 1;
        RightCommand?.Execute(null);
    }

    private void ApplySelection()
    {
        var selectedBg = Application.Current?.Resources["SurfaceAlt"] as Color ?? Color.FromArgb("#232327");
        var primary = Application.Current?.Resources["TextPrimary"] as Color ?? Colors.White;
        var secondary = Application.Current?.Resources["TextSecondary"] as Color ?? Colors.Gray;

        if (SelectedIndex == 0)
        {
            LeftBorder.BackgroundColor = selectedBg;
            RightBorder.BackgroundColor = Colors.Transparent;
            LeftLabel.TextColor = primary;
            RightLabel.TextColor = secondary;
        }
        else
        {
            LeftBorder.BackgroundColor = Colors.Transparent;
            RightBorder.BackgroundColor = selectedBg;
            LeftLabel.TextColor = secondary;
            RightLabel.TextColor = primary;
        }
    }
}