using Memoseum.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;

namespace Memoseum.Views;

public sealed partial class CreateTemplatePage : Page
{
    public CreateTemplateViewModel ViewModel { get; }

    public CreateTemplatePage()
    {
        ViewModel = App.Services.GetRequiredService<CreateTemplateViewModel>();
        this.InitializeComponent();
    }
}