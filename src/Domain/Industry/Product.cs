using System.Diagnostics;
using Domain.Meta;

namespace Domain.Industry;

public class Product : InvType
{
    public int QuantityProducedPerRun { get; set; }
    public decimal? SuccessChance { get; set; }
    public long BlueprintTypeId { get; set; }
    public OrderActivity Activity { get; set; }
}
