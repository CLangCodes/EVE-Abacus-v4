namespace Application.Users.ConfirmUserEmail;

public sealed record ConfirmUserEmailCommand(string UserId, string Code);
