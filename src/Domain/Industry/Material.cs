using System.Diagnostics;
using Domain.Meta;

namespace Domain.Industry;

public class Material : InvType
{
    public int Quantity { get; set; }
    public OrderActivity Activity { get; set; }
}
