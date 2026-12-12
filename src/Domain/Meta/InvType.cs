using SharedKernel;

namespace Domain.Meta;

public class InvType
{
    public long TypeId { get; set; }
    public long GroupId { get; set; }
    public string TypeName { get; set; }
    public string? Description { get; set; }
    public double? Mass { get; set; }
    public double? Volume { get; set; }
    public double? Capacity { get; set; }
    public int PortionSize { get; set; }
    public long? FactionId { get; set; }
    public byte? RaceId { get; set; }
    public double? BasePrice { get; set; }
    public bool Published { get; set; }
    public long? MarketGroupId { get; set; }
    public long? GraphicId { get; set; }
    public double? Radius { get; set; }
    public long? IconId { get; set; }
    public long? SoundId { get; set; }
    public long? MetaGroupId { get; set; }
    public long? VariationparentTypeId { get; set; }
}