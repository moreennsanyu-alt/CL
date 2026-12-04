using ClinicManager.Win.Presentation.Mvvm;
using Prism.Commands;
using System.Threading.Tasks;
using DevExpress.Mvvm;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel.DataAnnotations;
using ThisAssembly.Constants;

namespace ClinicManager.Win.ViewModels;

public partial class LoginViewModel(Func<string, string, Task<string>> loginFunction) 
: ViewModelBase
{
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Username is required.")]
    string username = "Admin";
    
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Password is required.")]
    string password = "123";
    
    [ObservableProperty]
    string errorMessage;
    
    public bool IsAuthSuccess { get; set; }
    
    Func<string, string, Task<string>> LoginFunction = loginFunction;

    ICurrentWindowService CurrentWindowService => ServiceContainer.GetService<ICurrentWindowService>();

    [RelayCommand]
    async Task Login() {
        ErrorMessage = await LoginFunction(Username, Password);
        if (!string.IsNullOrEmpty(ErrorMessage))
            return;
        IsAuthSuccess = true;
        CurrentWindowService.Close();
    }
    
    bool CanLogin() => !string.IsNullOrEmpty(Username) && !string.IsNullOrEmpty(Password);

    private string GetStatusMessage(LoginResult loginResult)
{
    switch (loginResult)
    {
        case LoginResult.Success:
            return LoginMessages.Success;
        case LoginResult.InvalidCredentials:
            return LoginMessages.InvalidCredentials;
        case LoginResult.UserNotFound:
            return LoginMessages.UserNotFound;
        case LoginResult.AccountLocked:
            return LoginMessages.AccountLocked;
        case LoginResult.AccountDisabled:
            return LoginMessages.AccountDisabled;
        case LoginResult.EmailNotVerified:
            return LoginMessages.EmailNotVerified;
        case LoginResult.PasswordExpired:
            return LoginMessages.PasswordExpired;
        case LoginResult.TwoFactorRequired:
            return LoginMessages.TwoFactorRequired;
        case LoginResult.TooManyAttempts:
            return LoginMessages.TooManyAttempts;
        case LoginResult.NetworkError:
            return LoginMessages.NetworkError;
        case LoginResult.ServiceUnavailable:
            return LoginMessages.ServiceUnavailable;
        case LoginResult.UnknownError:
            return LoginMessages.UnknownError;
        default:
            return string.Empty;
    }
}
}

