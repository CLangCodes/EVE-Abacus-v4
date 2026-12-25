using System.Diagnostics;
using Domain.Meta;

namespace Domain.Industry;

public class Blueprint : InvType
{
    public OrderActivity Activity { get; set; } = OrderActivity.Manufacturing;
    public TimeSpan TimeSpan { get; set; }
    public IEnumerable<Material> Materials { get; set; } = [];
    public Product Product { get; set; }
    public long MaterialEfficiency { get; set; }
    public long TimeEfficiency { get; set; }
}
