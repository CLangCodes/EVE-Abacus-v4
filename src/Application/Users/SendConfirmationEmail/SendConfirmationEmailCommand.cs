using System.Windows.Input;
using Application.Abstractions.Messaging;

namespace Application.Users.SendConfirmationEmail;

public sealed record SendConfirmationEmailCommand(string UserId, string Email, Uri ReturnUrl)
 : ICommand<SendConfirmationEmailResponse>;
