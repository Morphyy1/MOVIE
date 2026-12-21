using MOVIE.ViewModels;

namespace MOVIE.Pages;

public partial class MyListPage : ContentPage
{
    private readonly MyListViewModel _vm;

    public MyListPage(MyListViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Load();
    }
}