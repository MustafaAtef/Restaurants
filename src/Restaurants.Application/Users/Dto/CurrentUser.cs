namespace Restaurants.Application.Users.Dto;

public class CurrentUser
{
    public Guid Id
    {
        get; set;
    }
    public string Email { get; set; } = string.Empty;
    public IEnumerable<string> Roles { get; set; } = Enumerable.Empty<string>();

    public bool IsInRole(string role)
    {
        return Roles.Contains(role);
    }
}
