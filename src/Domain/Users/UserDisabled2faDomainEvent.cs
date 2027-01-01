using System;
using System.Collections.Generic;
using System.Text;
using SharedKernel;

namespace Domain.Users;

public sealed record UserDisabledTwoFactorAuthenticationDomainEvent(
    Guid UserId,
    DateTime Timestamp
    ) : IDomainEvent;
