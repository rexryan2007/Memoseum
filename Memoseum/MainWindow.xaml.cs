using Memoseum.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;


namespace Memoseum
{

    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            var navigationService = App.Services.GetRequiredService<INavigationService>();
            navigationService.Initialize(RootFrame);

            AppWindow.SetIcon("Assets/AppIcon.ico");


            RootFrame.Navigate(typeof(Views.MainPage));
        }
    }
}
