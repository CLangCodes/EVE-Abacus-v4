using System.Windows.Input;
using Application.Abstractions.Messaging;

namespace Application.Users.Manage.SendResetPasswordEmail;

public sealed record SendResetPasswordEmailCommand(string Email)
 : ICommand<SendResetPasswordEmailResponse>;
