using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using Restaurants.Application.Users.Services;
using Restaurants.Domain.Constants;

namespace Restaurants.Application.Test.Users;

public class UserServiceTests
{

    [Fact]
    public void GetCurrentUser_ShouldReturnCurrentUser_WhenUserIsAuthenticated()
    {
        // Arrange
        var httpContextAccessorMoq = new Mock<IHttpContextAccessor>();
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Email, "testuser@test.com"),
            new Claim(ClaimTypes.Role, UserRoles.Admin),
            new Claim(ClaimTypes.Role, UserRoles.User)
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        httpContextAccessorMoq.Setup(x => x.HttpContext).Returns(new DefaultHttpContext
        {
            User = new ClaimsPrincipal(identity)
        });
        var userService = new UserService(httpContextAccessorMoq.Object);

        // Act
        var currentUser = userService.GetCurrentUser();

        // Assert
        currentUser.Should().NotBeNull();
        currentUser.Email.Should().Be("testuser@test.com");
        currentUser.Roles.Should().Contain(new[] { UserRoles.Admin, UserRoles.User });
        currentUser.Id.Should().Be(Guid.Parse(claims[0].Value));
    }

    [Fact]
    public void GetCurrentUser_ShouldReturnNull_WhenUserIsNotAuthenticated()
    {
        // Arrange
        var httpContextAccessorMoq = new Mock<IHttpContextAccessor>();
        var identity = new ClaimsIdentity(); // No authentication type means not authenticated
        httpContextAccessorMoq.Setup(x => x.HttpContext).Returns(new DefaultHttpContext
        {
            User = new ClaimsPrincipal(identity)
        });
        var userService = new UserService(httpContextAccessorMoq.Object);

        // Act
        var currentUser = userService.GetCurrentUser();

        // Assert
        currentUser.Should().BeNull();
    }

    [Fact]
    public void GetCurrentUser_ShouldThrowInvalidOperationException_WhenHttpContextIsNull()
    {
        // Arrange
        var httpContextAccessorMoq = new Mock<IHttpContextAccessor>();
        httpContextAccessorMoq.Setup(x => x.HttpContext).Returns((HttpContext?)null);
        var userService = new UserService(httpContextAccessorMoq.Object);

        // Act
        Action act = () => userService.GetCurrentUser();

        // Assert
        act.ShouldThrow<InvalidOperationException>()
            .WithMessage("Http context is not available.");
    }
}
