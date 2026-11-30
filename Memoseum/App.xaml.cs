using Memoseum.Data;
using Memoseum.ViewModels;
using Memoseum.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Memoseum.Services;


namespace Memoseum
{

    public partial class App : Application
    {

        public static Window Window { get; private set; } = null!;


        public static Microsoft.UI.Dispatching.DispatcherQueue DispatcherQueue { get; private set; } = null!;


        public static nint WindowHandle =>
            WinRT.Interop.WindowNative.GetWindowHandle(Window);


        public static IServiceProvider Services { get; private set; } = null!;

        public App()
        {
            InitializeComponent();

            var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Memoseum", "memoseum.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

            var services = new ServiceCollection();
            services.AddDbContextFactory<MemoseumDb>(x => x.UseSqlite($"Data Source={dbPath}"));
            services.AddSingleton<IEntryRepository, EfEntryRepository>();
            services.AddSingleton<ITagRepository, EfTagRepository>();
            services.AddSingleton<ITemplateRepository, EfTemplateRepository>();
            services.AddSingleton<IUserSettingsRepository, EfUserSettingsRepository>();
            services.AddSingleton<IStatsService, EfStatsService>();
            services.AddSingleton<ScoringService>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddTransient<MainPageViewModel>();
            services.AddTransient<EntryDetailViewModel>();
            services.AddTransient<SettingsViewModel>();
            services.AddTransient<CreateEntryViewModel>();
            services.AddTransient<CreateTemplateViewModel>();
            services.AddTransient<AdvancedSearchViewModel>();
            Services = services.BuildServiceProvider();
        }


        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            using (var db = Services.GetRequiredService<IDbContextFactory<MemoseumDb>>().CreateDbContext())
            {
                db.Database.Migrate();
            }
            Window = new MainWindow();
            DispatcherQueue = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
            Window.Activate();
        }
    }
}
