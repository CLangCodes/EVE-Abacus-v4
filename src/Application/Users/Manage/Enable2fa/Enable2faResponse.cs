namespace Application.Users.Manage.Enable2fa;

public sealed record Enable2faResponse(IEnumerable<string> RecoveryCodes);
