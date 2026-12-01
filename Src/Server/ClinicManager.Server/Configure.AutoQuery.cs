using ServiceStack;

[assembly: HostingStartup(typeof(ClinicManagerApi.ConfigureAutoQuery))]

namespace ClinicManagerApi;

public class ConfigureAutoQuery : IHostingStartup
{
    public void Configure(IWebHostBuilder builder) => builder
        .ConfigureServices(services => {
            services.AddPlugin(new AutoQueryFeature {
                MaxLimit = 1000,
                //IncludeTotal = true,
            });
        });
}
