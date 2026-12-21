namespace MOVIE.Views;

public partial class BottomTabBarView : ContentView
{
    public static readonly BindableProperty ActiveTabProperty =
        BindableProperty.Create(nameof(ActiveTab), typeof(string), typeof(BottomTabBarView), "home",
            propertyChanged: OnActiveTabChanged);

    public string ActiveTab
    {
        get => (string)GetValue(ActiveTabProperty);
        set => SetValue(ActiveTabProperty, value);
    }

    public BottomTabBarView()
    {
        InitializeComponent();
        ApplyActive();
    }

    private static void OnActiveTabChanged(BindableObject bindable, object oldValue, object newValue)
        => ((BottomTabBarView)bindable).ApplyActive();

    private void ApplyActive()
    {
        // home: красная = home.png, серая = home_gray.png
        HomeIcon.Source = ActiveTab == "home" ? "home.png" : "home_gray.png";

        // search: красная = search_red.png, серая = search.png
        SearchIcon.Source = ActiveTab == "search" ? "search_red.png" : "search.png";

        // list: красная = list_red.png, серая = list.png
        MyListIcon.Source = ActiveTab == "mylist" ? "list_red.png" : "list.png";

        // profile: красная = account_circle.png, серая = account_circle_gray.png
        ProfileIcon.Source = ActiveTab == "profile" ? "account_circle.png" : "account_circle_gray.png";
    }

    private async void OnHomeTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("//home");

    private async void OnSearchTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("//search");

    private async void OnMyListTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("//mylist");

    private async void OnProfileTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("//profile");
}