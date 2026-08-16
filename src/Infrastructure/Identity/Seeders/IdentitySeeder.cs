using Microsoft.AspNetCore.Identity;
using RequestApproval.Application.Common.Constants;

namespace RequestApproval.Infrastructure.Identity.Seeders;

public sealed class IdentitySeeder(
    RoleManager<IdentityRole<Guid>> roleManager,
    UserManager<ApplicationUser> userManager)
{
    public async Task SeedAsync()
    {
        var roles = new[]
        {
            RoleConstants.Employee,
            RoleConstants.Manager,
            RoleConstants.Finance
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole<Guid>(role));

                EnsureSuccess(result);
            }
        }

        await CreateUserAsync(
            "employee1",
            "employee1@test.com",
            "Employee@123",
            "Employee",
            "One",
            RoleConstants.Employee);

        await CreateUserAsync(
            "employee2",
            "employee2@test.com",
            "Employee@123",
            "Employee",
            "Two",
            RoleConstants.Employee);

        await CreateUserAsync(
            "manager1",
            "manager1@test.com",
            "Manager@123",
            "Manager",
            "One",
            RoleConstants.Manager);

        await CreateUserAsync(
            "finance1",
            "finance1@test.com",
            "Finance@123",
            "Finance",
            "One",
            RoleConstants.Finance);
    }

    private async Task CreateUserAsync(
        string username,
        string email,
        string password,
        string firstName,
        string lastName,
        string role)
    {
        var user = await userManager.FindByNameAsync(username);

        if (user is not null)
            return;

        user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = username,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(
            user,
            password);

        EnsureSuccess(result);

        result = await userManager.AddToRoleAsync(
            user,
            role);

        EnsureSuccess(result);
    }

    private static void EnsureSuccess(
        IdentityResult result)
    {
        if (result.Succeeded)
            return;

        var errors = string.Join(
            " | ",
            result.Errors.Select(x => x.Description));

        throw new InvalidOperationException(errors);
    }
}