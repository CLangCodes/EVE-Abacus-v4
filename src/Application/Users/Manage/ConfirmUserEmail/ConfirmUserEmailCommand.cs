using System.Windows.Input;
using Application.Abstractions.Messaging;

namespace Application.Users.Manage.ConfirmUserEmail;

public sealed record ConfirmUserEmailCommand(string UserId, string Code) : ICommand<ConfirmUserEmailResponse>;
