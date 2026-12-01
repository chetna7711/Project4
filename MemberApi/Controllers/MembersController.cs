using MemberApi.Common;
using MemberApi.Dtos;
using MemberApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MemberApi.Controllers;

[ApiController]
[Route("api/members")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<RegisterResponse>> Register([FromBody] RegisterRequest request)
    {
        var response = await _memberService.RegisterAsync(request);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ProfileResponse>> GetMe()
    {
        var memberId = User.GetMemberId();
        var response = await _memberService.GetProfileAsync(memberId);
        return Ok(response);
    }

    [Authorize]
    [HttpPut("me")]
    public async Task<ActionResult<ProfileResponse>> UpdateMe([FromBody] UpdateProfileRequest request)
    {
        var memberId = User.GetMemberId();
        var response = await _memberService.UpdateProfileAsync(memberId, request);
        return Ok(response);
    }

    [Authorize]
    [HttpPost("me/change-password")]
    public async Task<ActionResult<MessageResponse>> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var memberId = User.GetMemberId();
        var response = await _memberService.ChangePasswordAsync(memberId, request);
        return Ok(response);
    }
}
