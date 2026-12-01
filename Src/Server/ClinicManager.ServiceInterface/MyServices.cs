using ServiceStack;
using ClinicManagerApi.ServiceModel;

namespace ClinicManagerApi.ServiceInterface;

public class MyServices : Service
{
    public object Any(Hello request)
    {
        return new HelloResponse { Result = $"Hello, {request.Name}!" };
    }
}