using Memoseum.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Memoseum.Views;

public sealed partial class CreateEntryPage : Page
{
    public CreateEntryViewModel ViewModel { get; }

    public CreateEntryPage()
    {
        ViewModel = App.Services.GetRequiredService<CreateEntryViewModel>();
        this.InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await ViewModel.LoadCommand.ExecuteAsync(null);
    }
}