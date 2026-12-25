using Application.Abstractions.Messaging;

namespace Application.Users.Register;

public sealed record RegisterUserCommand(
    string Email,
    string Password, 
    Uri ReturnUrl)
    : ICommand<RegisterUserResponse>;
