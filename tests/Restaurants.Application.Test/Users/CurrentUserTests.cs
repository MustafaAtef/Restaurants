using FluentAssertions;
using Restaurants.Application.Users.Dto;
using Restaurants.Domain.Constants;

namespace Restaurants.Application.Test.Users;

public class CurrentUserTests
{
    [Fact]
    public void IsInRole_UserIsInRole_ReturnsTrue()
    {
        // Arrange
        var user = new CurrentUser
        {
            Id = Guid.NewGuid(),
            Email = "testuser@test.com",
            Roles = [UserRoles.Admin, UserRoles.Owner]
        };

        // Act
        var result = user.IsInRole(UserRoles.Admin);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsInRole_UserIsNotInRole_ReturnsFalse()
    {
        // Arrange
        var user = new CurrentUser
        {
            Id = Guid.NewGuid(),
            Email = "testuser@test.com",
            Roles = [UserRoles.User]
        };
        // Act
        var result = user.IsInRole(UserRoles.Admin);
        // Assert
        result.Should().BeFalse();
    }
}
