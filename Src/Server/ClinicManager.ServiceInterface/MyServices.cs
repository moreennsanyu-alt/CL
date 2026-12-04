using ServiceStack;
using ClinicManager.ServiceModel;

namespace ClinicManager.ServiceInterface;

public class MyServices : Service
{
    public object Any(Hello request)
    {
        return new HelloResponse { Result = $"Hello, {request.Name}!" };
    }
}
