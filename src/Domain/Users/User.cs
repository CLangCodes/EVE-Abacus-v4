using SharedKernel;

namespace Domain.Users;

/// <summary>
/// The root User Entity definition.
/// </summary>
public sealed class User : Entity
{
    public Guid Id { get; set; }
    public string Email { get; set; }

    public User(
        Guid id, 
        string email)
    {
        Id = id;
        Email = email;
    }
}
