using Food_Hub.Application.Implementation.Authentication;
using Food_Hub.Application.Models.Dto.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Food_Hub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // =============== SIGNUP ===============

        [HttpPost("signup")]
        [AllowAnonymous]
        public async Task<IActionResult> SignUp([FromBody] SignUpDto dto)
        {
            try
            {
                await _authService.SignUpAsync(dto.Name, dto.Email, dto.Password, dto.Role);
                return Ok(new
                {
                    message = "User created successfully. Please check your email for the confirmation code."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // =============== CONFIRM SIGNUP (CODE) ===============

        [HttpPost("confirm-signup")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmSignUp([FromBody] ConfirmSignUpDto dto)
        {
            try
            {
                await _authService.ConfirmSignUpAsync(dto.Email, dto.Code);
                return Ok(new { message = "Account confirmed successfully. You can now login." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // =============== RESEND CONFIRMATION CODE ===============

        [HttpPost("resend-confirmation")]
        [AllowAnonymous]
        public async Task<IActionResult> ResendConfirmation([FromBody] ResendConfirmationDto dto)
        {
            try
            {
                await _authService.ResendConfirmationCodeAsync(dto.Email);
                return Ok(new { message = "Confirmation code resent successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // =============== LOGIN ===============

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto.Email, dto.Password);

                return Ok(new
                {
                    accessToken = result.AccessToken,
                    idToken = result.IdToken,
                    role = result.Role
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // =============== FORGOT PASSWORD (SEND CODE) ===============

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            try
            {
                await _authService.ForgotPasswordAsync(dto.Email);
                return Ok(new { message = "Password reset code sent to your email." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // =============== RESET PASSWORD (CODE + NEW PASSWORD) ===============

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            try
            {
                await _authService.ConfirmForgotPasswordAsync(dto.Email, dto.Code, dto.NewPassword);
                return Ok(new { message = "Password has been reset successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // =============== CHANGE PASSWORD (USER LOGGED IN) ===============

        [HttpPost("change-password")]
        [Authorize] // محتاج توكن
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            try
            {
                // نحاول نجيب التوكن من الـ Body أو من الـ Authorization Header
                var accessToken = dto.AccessToken;

                if (string.IsNullOrWhiteSpace(accessToken))
                {
                    var authHeader = Request.Headers["Authorization"].ToString();
                    if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                    {
                        accessToken = authHeader.Substring("Bearer ".Length).Trim();
                    }
                }

                if (string.IsNullOrWhiteSpace(accessToken))
                {
                    return BadRequest(new { message = "Access token is required." });
                }

                await _authService.ChangePasswordAsync(accessToken, dto.OldPassword, dto.NewPassword);
                return Ok(new { message = "Password changed successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
