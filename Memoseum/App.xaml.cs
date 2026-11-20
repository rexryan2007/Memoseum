using Memoseum.Data;
using Memoseum.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Memoseum
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// The main application window. Use <c>App.Window</c> from any class that needs
        /// the window reference (for dialogs, pickers, interop, etc.).
        /// </summary>
        public static Window Window { get; private set; } = null!;

        /// <summary>
        /// The UI thread dispatcher. Use <c>App.DispatcherQueue</c> to marshal calls
        /// to the UI thread. Fully qualified to avoid CS0104 ambiguity with
        /// <see cref="Windows.System.DispatcherQueue"/>.
        /// </summary>
        public static Microsoft.UI.Dispatching.DispatcherQueue DispatcherQueue { get; private set; } = null!;

        /// <summary>
        /// The native window handle (HWND). Use for file pickers,
        /// <c>DataTransferManager</c>, and any WinRT interop that requires
        /// <c>InitializeWithWindow</c>.
        /// </summary>
        public static nint WindowHandle =>
            WinRT.Interop.WindowNative.GetWindowHandle(Window);


        public static IServiceProvider Services { get; private set; } = null!;
        /// <summary>
        /// Initializes the singleton application object.
        /// </summary>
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
            services.AddTransient<MainPageViewModel>();
            Services = services.BuildServiceProvider();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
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
