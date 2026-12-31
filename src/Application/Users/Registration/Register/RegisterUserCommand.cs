using Application.Abstractions.Messaging;

namespace Application.Users.Registration.Register;

public sealed record RegisterUserCommand(
    string Email,
    string Password, 
    Uri ReturnUrl)
    : ICommand<RegisterUserResponse>;
