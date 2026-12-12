using System.Diagnostics;
using Domain.Meta;

namespace Domain.Industry;
public enum Activty
{
    Manufacturing = 1,
    TimeEfficiencyResearch = 3,
    MaterialEfficiencyResearch = 4,
    Copying = 5,
    Invention = 8,
    Reactions = 9
}
public sealed class Blueprint : InvType
{
    public Activty Activity { get; set; } = Activty.Manufacturing;
    public TimeSpan TimeSpan { get; set; }
    public IEnumerable<Material> Materials { get; set; } = [];
    public Product Product { get; set; }
    public long MaterialEfficiency { get; set; }
    public long TimeEfficiency { get; set; }
}
