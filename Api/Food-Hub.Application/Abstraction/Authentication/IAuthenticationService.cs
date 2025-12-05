using System.Threading.Tasks;

namespace Food_Hub.Application.Abstraction.Authentication
{
    /// <summary>
    /// Interface for AWS Cognito authentication operations
    /// </summary>
    public interface IAuthenticationService
    {
        Task SignUpAsync(string name, string email, string password, string role);
        Task ConfirmSignUpAsync(string email, string confirmationCode);
        Task ResendConfirmationCodeAsync(string email);
        Task<(string AccessToken, string IdToken, string Role)> LoginAsync(string email, string password);
        Task ForgotPasswordAsync(string email);
        Task ConfirmForgotPasswordAsync(string email, string confirmationCode, string newPassword);
        Task ChangePasswordAsync(string accessToken, string oldPassword, string newPassword);
    }
}
