using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Food_Hub.Application.Abstraction.Authentication;
using Microsoft.Extensions.Configuration;

namespace Food_Hub.Application.Implementation.Authentication
{
    public class AuthService : IAuthenticationService

    {
        private readonly IAmazonCognitoIdentityProvider _cognito;
        private readonly string _userPoolId;
        private readonly string _clientId;
        private readonly ILocalUserService _localUserService;

        public AuthService(
            IAmazonCognitoIdentityProvider cognito,
            IConfiguration config,
            ILocalUserService localUserService)
        {
            _cognito = cognito;
            _localUserService = localUserService;
            _userPoolId = config["Cognito:UserPoolId"];
            _clientId = config["Cognito:ClientId"];
        }

        // =========== 1) SIGNUP ===========

        public async Task SignUpAsync(string name, string email, string password, string role)
        {
            // 1) SignUp في Cognito
            var request = new SignUpRequest
            {
                ClientId = _clientId,
                Username = email,
                Password = password,
                UserAttributes = new List<AttributeType>
                {
                    new AttributeType { Name = "email",       Value = email },
                    new AttributeType { Name = "name",        Value = name  },
                    new AttributeType { Name = "custom:role", Value = role } // "Customer" or "Merchant"
                }
            };

            await _cognito.SignUpAsync(request);
            // Cognito هيبعت كود تأكيد على الإيميل لو ال Pool متظبطة Email verification

            // 2) إنشاء user في DB عندك (Identity) عن طريق Infrastructure
            await _localUserService.CreateUserAsync(name, email, role);
        }

        // =========== 2) CONFIRM SIGNUP (الكود من الإيميل) ===========

        public async Task ConfirmSignUpAsync(string email, string confirmationCode)
        {
            // 1) تأكيد في Cognito
            var request = new ConfirmSignUpRequest
            {
                ClientId = _clientId,
                Username = email,
                ConfirmationCode = confirmationCode
            };

            await _cognito.ConfirmSignUpAsync(request);

            // 2) نجيب sub من Cognito (unique id لكل user)
            var getUserResponse = await _cognito.AdminGetUserAsync(new AdminGetUserRequest
            {
                UserPoolId = _userPoolId,
                Username = email
            });

            var sub = getUserResponse.UserAttributes
                                     .FirstOrDefault(a => a.Name == "sub")
                                     ?.Value;

            // 3) نحدّث اليوزر في DB: EmailConfirmed + CognitoSub
            await _localUserService.ConfirmUserAsync(email, sub);
        }

        // (اختياري) لو عايز تعيد إرسال كود التفعيل

        public async Task ResendConfirmationCodeAsync(string email)
        {
            var request = new ResendConfirmationCodeRequest
            {
                ClientId = _clientId,
                Username = email
            };

            await _cognito.ResendConfirmationCodeAsync(request);
        }

        // =========== 3) LOGIN ===========

        public async Task<(string AccessToken, string IdToken, string Role)> LoginAsync(string email, string password)
        {
            var authRequest = new InitiateAuthRequest
            {
                ClientId = _clientId,
                AuthFlow = AuthFlowType.USER_PASSWORD_AUTH,
                AuthParameters = new Dictionary<string, string>
                {
                    { "USERNAME", email },
                    { "PASSWORD", password }
                }
            };

            var authResponse = await _cognito.InitiateAuthAsync(authRequest);

            var idToken = authResponse.AuthenticationResult.IdToken;
            var accessToken = authResponse.AuthenticationResult.AccessToken;

            // extract role from IdToken
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(idToken);
            var role = jwt.Claims.FirstOrDefault(c => c.Type == "custom:role")?.Value ?? "Customer";

            // (اختياري) تحديث آخر Login في DB
            await _localUserService.UpdateLastLoginAsync(email);

            return (accessToken, idToken, role);
        }

        // =========== 4) FORGOT PASSWORD (يبعت كود على الإيميل) ===========

        public async Task ForgotPasswordAsync(string email)
        {
            var request = new ForgotPasswordRequest
            {
                ClientId = _clientId,
                Username = email
            };

            await _cognito.ForgotPasswordAsync(request);
            // Cognito هيبعت كود reset password على الإيميل
        }

        // =========== 5) RESET PASSWORD (باستخدام الكود + الباسورد الجديد) ===========

        public async Task ConfirmForgotPasswordAsync(string email, string confirmationCode, string newPassword)
        {
            var request = new ConfirmForgotPasswordRequest
            {
                ClientId = _clientId,
                Username = email,
                ConfirmationCode = confirmationCode,
                Password = newPassword
            };

            await _cognito.ConfirmForgotPasswordAsync(request);
        }

        // =========== 6) CHANGE PASSWORD (والمستخدم لوج إن) ===========

        public async Task ChangePasswordAsync(string accessToken, string oldPassword, string newPassword)
        {
            var request = new ChangePasswordRequest
            {
                AccessToken = accessToken,
                PreviousPassword = oldPassword,
                ProposedPassword = newPassword
            };

            await _cognito.ChangePasswordAsync(request);
        }
    }
}
