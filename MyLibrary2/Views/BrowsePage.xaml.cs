using MyLibrary2.ViewModels;
using MauiIcons.Core;

namespace MyLibrary2.Views;

public partial class BrowsePage : ContentPage
{
    public BrowsePage(BrowseViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _ = new MauiIcon();
    }
}
