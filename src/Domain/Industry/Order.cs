using SharedKernel;

namespace Domain.Industry;
/// <summary>
/// The entity representing one order utilizing one or more blueprints. 
/// All blueprints contained in this object must be of the same type, 
/// activity, and research level.
/// </summary>
public sealed class Order : Entity
{
    public long OrderId { get; set; }
    public long BatchId { get; set; }
    //public Batch? Batch { get; set; }
    public long? ParentOrderId { get; set; }
    public Order? ParentOrder { get; set; }
    public ICollection<Order> ChildrenOrders { get; } = [];
    public long BlueprintTypeId { get; set; }
    public byte ActivityId { get; set; }
    public string BlueprintName { get; set; } = string.Empty;
    public long ProductTypeId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Copies { get; set; }
    public int Runs { get; set; }
    public int ProducedPerRun { get; set; } = 1;
    public int MaterialEfficiency { get; set; }
    public int TimeEfficiency { get; set; }
    public long? ParentBlueprintTypeId { get; set; }

    public int YieldQuantity() => Copies * Runs * ProducedPerRun;

    public static Order Create(
        long batchId,
        long? parentOrderId,
        long blueprintTypeId,
        byte activityId,
        string blueprintName,
        long productTypeId,
        string productName,
        int copies,
        int runs,
        int materialEfficiency,
        int timeEfficiency,
        long? parentBlueprintTypeId)
    {
        return new Order
        {
            BatchId = batchId,
            ParentOrderId = parentOrderId,
            BlueprintTypeId = blueprintTypeId,
            ActivityId = activityId,
            BlueprintName = blueprintName,
            ProductTypeId = productTypeId,
            ProductName = productName,
            Copies = copies,
            Runs = runs,
            MaterialEfficiency = materialEfficiency,
            TimeEfficiency = timeEfficiency,
            ParentBlueprintTypeId = parentBlueprintTypeId,
        };
    }

    public void Update(
        long blueprintTypeId,
        byte activityId,
        string blueprintName,
        long productTypeId,
        string productName,
        int copies,
        int runs,
        int materialEfficiency,
        int timeEfficiency,
        long? parentBlueprintTypeId)
    {
        BlueprintTypeId = blueprintTypeId;
        ActivityId = activityId;
        BlueprintName = blueprintName;
        ProductTypeId = productTypeId;
        ProductName = productName;
        Copies = copies;
        Runs = runs;
        MaterialEfficiency = materialEfficiency;
        TimeEfficiency = timeEfficiency;
        ParentBlueprintTypeId = parentBlueprintTypeId;
    }
}
