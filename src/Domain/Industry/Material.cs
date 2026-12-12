using System.Diagnostics;
using Domain.Meta;

namespace Domain.Industry;

public sealed class Material : InvType
{
    public int Quantity { get; set; }
    public Activity Activity { get; set; }
}
