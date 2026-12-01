using MemberApi.Dtos;
using MemberApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MemberApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var response = await _authService.LoginAsync(request);
        return Ok(response);
    }

    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<ActionResult<ForgotPasswordResponse>> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var response = await _authService.ForgotPasswordAsync(request);
        return Ok(response);
    }

    [AllowAnonymous]
    [HttpPost("verify-security-answer")]
    public async Task<ActionResult<VerifySecurityAnswerResponse>> VerifySecurityAnswer(
        [FromBody] VerifySecurityAnswerRequest request)
    {
        var response = await _authService.VerifySecurityAnswerAsync(request);
        return Ok(response);
    }

    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<ActionResult<MessageResponse>> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var response = await _authService.ResetPasswordAsync(request);
        return Ok(response);
    }

    [Authorize]
    [HttpPost("logout")]
    public ActionResult<MessageResponse> Logout()
    {
        // Version 1 keeps no token blacklist or revocation table on the server.
        // The token stays valid until it expires (60 minutes), so the client must delete it.
        // Once the token expires, the member has to log in again.
        return Ok(new MessageResponse
        {
            Message = "Logged out successfully"
        });
    }
}
