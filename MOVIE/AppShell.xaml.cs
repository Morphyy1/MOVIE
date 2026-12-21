using MOVIE.Pages;

namespace MOVIE;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("moviedetails", typeof(MovieDetailsPage));
    }
    
    
}