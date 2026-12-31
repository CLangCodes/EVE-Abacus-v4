using Application.Abstractions.Messaging;

namespace Application.Users.Login.LoginWithPassword;

public sealed record LoginWithPasswordCommand(string Email, string Password) : ICommand<LoginWithPasswordResponse>;
