namespace ALB.DataModel.PriceModels;

public sealed class PriceChange
{
    public long Id { get; set; }
    public Guid ActorId { get; set; }
    public int? ProductId { get; set; }
    public int? GroupId { get; set; }
    public int? SupplierId { get; set; }
    public DateTime At { get; set; }
    public required string Operation { get; set; }
}
