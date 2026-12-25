using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Authorization;

public class ApplicationRole : IdentityRole<Guid>
{
}
