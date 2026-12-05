using System.Windows;
using ClinicManager.Win.Net.Http;
using ClinicManager.Win.Presentation.Mvvm;
using ClinicManager.Win.ViewModels;
using ClinicManager.Win.Views;
using ClinicManager.Win.Services;
using DryIoc;
using DryIoc.Microsoft.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Regions;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using DevExpress.Xpf.Core;
using Container = DryIoc.Container;
using System.Runtime;

namespace ClinicManager.Win;

public partial class App : PrismApplication
{
    private LoginWindow _loginWindow;

    private bool _isInitialized;
    
    static App()
    {
        ProfileOptimization.SetProfileRoot(AppContext.BaseDirectory);
        ProfileOptimization.StartProfile("Startup.Profile");

        ApplicationThemeHelper.ApplicationThemeName = Theme.Win11LightName;
       
        PreloadThemes();
    }
    
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void PreloadThemes() {
        SplashScreenManager.CreateThemed().ShowOnStartup();
        ApplicationThemeHelper.Preload(PreloadCategories.Grid, PreloadCategories.LayoutControl);
    }

    
    /// <summary>
    /// Prism's DryIoc container with the Microsoft.Extensions.DependencyInjection adapter,
    /// so anything registered on an IServiceCollection (HttpClientFactory, logging, options...) is resolvable by Prism too.
    /// </summary>
    protected override IContainerExtension CreateContainerExtension()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);

        var container = new Container(CreateContainerRules())
            .WithDependencyInjectionAdapter(services);

        return new DryIocContainerExtension(container);
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddCmConfig(c =>
        {
            c.ApplicationName = "MyApp";
            c.Environment = "Staging";
            c.Port = 9092;
            c.EnableLogging = false;
            c.ConnectionString = "Server=...;";
        });
        //services.AddHttpClient<IApiClient, ApiClient>(client =>
        //{
        //    client.BaseAddress = new Uri("https://localhost:5001/");
       // });
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterSingleton<ILocalStorageService, LocalStorageService>();
        containerRegistry.RegisterSingleton<IIdentityService, IdentityService>();
        
        // Windows
        containerRegistry.Register<ILoginWindow,LoginWindow>();
        containerRegistry.AddTransient<LoginViewModel>();


        containerRegistry.Register<ShellWindow>();

        // Region views (navigation names == type names, see ViewNames)
        containerRegistry.RegisterForNavigation<MainView, MainViewModel>();
        containerRegistry.RegisterForNavigation<HomeView, HomeViewModel>();
        containerRegistry.RegisterForNavigation<DashboardView, DashboardViewModel>();
    }

    protected override Window CreateShell() => Container.Resolve<ShellWindow>();

    protected override async void OnInitialized()
    {

        var userLogged = await TryUserLogin();
        if (!userLogged)
        {
            return;
        }

        base.OnInitialized();
        
        await Task.CompletedTask;
    }
    
    private async Task<bool> TryUserLogin()
    {
        var userDataService = Container.Resolve<IUserDataService>();
        userDataService.Initialize();

        var identityService = Container.Resolve<IIdentityService>();
        if (!_isInitialized)
        {
            var config = Container.Resolve<AppConfig>();
            identityService.InitializeWithAadAndPersonalMsAccounts(config.IdentityClientId, "http://localhost");
        }

        identityService.LoggedIn += OnLoggedIn;
        identityService.LoggedOut += OnLoggedOut;

        var silentLoginSuccess = await identityService.AcquireTokenSilentAsync();
        if (!silentLoginSuccess || !identityService.IsAuthorized())
        {
            var loginWindow = Application.Current.Windows.OfType<LogInWindow>().FirstOrDefault();
            if (loginWindow != null)
            {
                loginWindow.Activate();
                loginWindow.WindowState = WindowState.Normal;
            }
            else
            {
                ShowLogInWindow();
                _isInitialized = true;
            }

            return false;
        }

        return true;
    }

    private void OnLoggedIn(object sender, EventArgs e)
    {
        if (!(Application.Current.MainWindow is ShellWindow))
        {
            Application.Current.MainWindow = CreateShell();
            RegionManager.UpdateRegions();
        }

        Application.Current.MainWindow.Show();
        _logInWindow.Close();
    }

    private void OnLoggedOut(object sender, EventArgs e)
    {
        ShowLogInWindow();
        Application.Current.MainWindow.Close();
    }

    private void ShowLogInWindow()
    {
        _logInWindow = Container.Resolve<LogInWindow>();
        _logInWindow.Show();
    }
    
 protected override Rules CreateContainerRules()
    {
        return Rules.Default.WithConcreteTypeDynamicRegistrations(reuse: Reuse.Transient)
                        .With(Made.Of(FactoryMethod.ConstructorWithResolvableArguments))
                        .WithFuncAndLazyWithoutRegistration()
                        .WithTrackingDisposableTransients()
                        //.WithoutFastExpressionCompiler()
                        .WithFactorySelector(Rules.SelectLastRegisteredFactory());
    }

    // App.xaml.cs
    protected override void ConfigureModuleCatalog(IModuleCatalog catalog)
    {
        var moduleTypes = typeof(App).Assembly
            .GetTypes()
            .Where(t => typeof(IModule).IsAssignableFrom(t)
                    && t is { IsAbstract: false, IsInterface: false });

        foreach (var type in moduleTypes)
            catalog.AddModule(type);   // WhenAvailable by default
    }
    protected override void ConfigureViewModelLocator()
    {
        ViewModelLocationProvider.SetDefaultViewModelFactory((viewModelType) => 
        {
            return Container.Resolve(viewModelType);
        });
        
        ViewModelLocationProvider.SetDefaultViewTypeToViewModelTypeResolver(viewType =>
        {
            var viewName = viewType.FullName;
            var assemblyName = viewType.Assembly.FullName;
            string viewModelName;

            if (viewName.EndsWith("Window"))
            {
                var baseName = viewName.Substring(0, viewName.Length - "Window".Length);
                viewModelName = ResolveFirst(assemblyName, baseName + "ViewModel", baseName + "WindowViewModel");
            }
            else if (viewName.EndsWith("Page"))
            {
                var baseName = viewName.Substring(0, viewName.Length - "Page".Length);
                viewModelName = ResolveFirst(assemblyName, baseName + "PageViewModel", baseName + "ViewModel");
            }
            else if (viewName.EndsWith("Control"))
            {
                var baseName = viewName.Substring(0, viewName.Length - "Control".Length);
                viewModelName = ResolveFirst(assemblyName, baseName + "ViewModel", baseName + "ControlViewModel");
            }
            else if (viewName.EndsWith("View"))
            {
                var baseName = viewName.Substring(0, viewName.Length - "View".Length);
                viewModelName = baseName + "ViewModel";
            }
            else
            {
                viewModelName = viewName + "ViewModel";
            }

            return Type.GetType($"{viewModelName}, {assemblyName}");
        });
    }

    private static string ResolveFirst(string assemblyName, string primaryName, string fallbackName)
    {
        return Type.GetType($"{primaryName}, {assemblyName}") != null ? primaryName : fallbackName;
    }
}
