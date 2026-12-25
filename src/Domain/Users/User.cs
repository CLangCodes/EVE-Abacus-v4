using SharedKernel;

namespace Domain.Users;

/// <summary>
/// The root User Entity definition.
/// </summary>
public sealed class User : Entity
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public User(
        Guid id, 
        string email, 
        string firstName, 
        string lastName)
    {
        Id = id;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
    }
}
