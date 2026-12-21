using System.Windows.Input;

namespace MOVIE.Views;

public partial class FilterChipView : ContentView
{
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(FilterChipView), "Все");

    public static readonly BindableProperty IsSelectedProperty =
        BindableProperty.Create(nameof(IsSelected), typeof(bool), typeof(FilterChipView), false,
            propertyChanged: OnIsSelectedChanged);

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(FilterChipView));

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(FilterChipView));

    public static readonly BindableProperty ChipBackgroundProperty =
        BindableProperty.Create(nameof(ChipBackground), typeof(Color), typeof(FilterChipView),
            Color.FromArgb("#1A1A1D"));

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public bool IsSelected
    {
        get => (bool)GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public Color ChipBackground
    {
        get => (Color)GetValue(ChipBackgroundProperty);
        set => SetValue(ChipBackgroundProperty, value);
    }

    public FilterChipView()
    {
        InitializeComponent();

        var tap = new TapGestureRecognizer();
        tap.Tapped += (s, e) =>
        {
            if (Command?.CanExecute(CommandParameter) == true)
                Command.Execute(CommandParameter);
        };
        GestureRecognizers.Add(tap);
    }

    private static void OnIsSelectedChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var chip = (FilterChipView)bindable;
        var isSelected = newValue is bool b && b;
        chip.ChipBackground = isSelected
            ? (Application.Current?.Resources["Accent"] as Color ?? Color.FromArgb("#E53935"))
            : (Application.Current?.Resources["Surface"] as Color ?? Color.FromArgb("#1A1A1D"));
    }
}