using Castle.Core.Configuration;
using CRNProductManagement.Domain.Entities;
using CRNProductManagement.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Moq;

public class AuthServiceTests
{
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;

private readonly Mock<RoleManager<IdentityRole>> _roleManagerMock;

    private readonly Mock<IConfiguration> _configurationMock;

    private readonly Mock<ApplicationDbContext> _contextMock;

    public AuthServiceTests()
    {
        var userStore =
            new Mock<IUserStore<ApplicationUser>>();

        _userManagerMock =
            new Mock<UserManager<ApplicationUser>>
            (
                userStore.Object,
                null!,
                null!,
                null!,
                null!,
                null!,
                null!,
                null!,
                null!
            );

        var roleStore =
            new Mock<IRoleStore<IdentityRole>>();

        _roleManagerMock =
            new Mock<RoleManager<IdentityRole>>
            (
                roleStore.Object,
                null!,
                null!,
                null!,
                null!
            );

        _configurationMock =
            new Mock<IConfiguration>();

        _contextMock =
            new Mock<ApplicationDbContext>();
    }

}
