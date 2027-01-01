using System;
using System.Collections.Generic;
using System.Text;
using SharedKernel;

namespace Domain.DomainEvents.Users.Manage.Password;

public sealed record PasswordWasResetDomainEvent(
    Guid UserId,
    DateTime Timestamp) : IDomainEvent;
