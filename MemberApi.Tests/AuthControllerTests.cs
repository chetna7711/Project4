using MemberApi.Controllers;
using MemberApi.Dtos;
using MemberApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace MemberApi.Tests;

public class AuthControllerTests
{
    [Fact]
    public void Logout_HasAuthorizeAttribute_AndReturnsLoggedOutMessage()
    {
        var method = typeof(AuthController).GetMethod(nameof(AuthController.Logout));
        Assert.NotNull(method);
        Assert.NotEmpty(method!.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true));

        var controller = new AuthController(new Mock<IAuthService>().Object);

        var actionResult = controller.Logout();

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<MessageResponse>(okResult.Value);
        Assert.Equal("Logged out successfully", response.Message);
    }
}
