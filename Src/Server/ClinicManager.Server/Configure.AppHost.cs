[assembly: HostingStartup(typeof(ClinicManagerApi.AppHost))]

namespace ClinicManager;

public class AppHost() : AppHostBase("ClinicManagerApi"), IHostingStartup
{
    public void Configure(IWebHostBuilder builder) => builder
        .ConfigureServices(services => {
            // Configure ASP.NET Core IOC Dependencies
        });

    public override void Configure()
    {
        // Configure ServiceStack, Run custom logic after ASP.NET Core Startup
        SetConfig(new HostConfig {
        });
    }
}
