namespace ClinicManager.Win.Services;

public class IdentityService(IOptions<ApplicationConfiguration> options) : IIdentityService
{
    public async Task<(LoginResult Result, string Message)> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        await Task.CompletedTask;
        return (LoginResult.Success,"Logged in successfully.");
    }
}
