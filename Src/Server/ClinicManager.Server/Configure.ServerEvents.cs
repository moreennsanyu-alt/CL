using ServiceStack;

[assembly: HostingStartup(typeof(ClinicManagerApi.ConfigureServerEvents))]

namespace ClinicManagerApi;

public class ConfigureServerEvents : IHostingStartup
{
    public void Configure(IWebHostBuilder builder) => builder
        .ConfigureServices(services => {
            services.AddPlugin(new ServerEventsFeature());
        });
}
