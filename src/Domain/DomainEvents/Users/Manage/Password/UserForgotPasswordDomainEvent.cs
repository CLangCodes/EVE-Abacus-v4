using System;
using System.Collections.Generic;
using System.Text;
using SharedKernel;

namespace Domain.DomainEvents.Users.Manage.Password;

public sealed record UserForgotPasswordDomainEvent(
    Guid UserId,
    DateTime Timestamp) : IDomainEvent;
