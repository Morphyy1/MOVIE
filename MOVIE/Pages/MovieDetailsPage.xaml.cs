using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOVIE.ViewModels;

namespace MOVIE.Pages;

public partial class MovieDetailsPage : ContentPage
{
    public MovieDetailsPage(MovieDetailsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}