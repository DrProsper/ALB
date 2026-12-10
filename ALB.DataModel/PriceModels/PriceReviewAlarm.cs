namespace ALB.DataModel.PriceModels;

public sealed class PriceReviewAlarm
{
    public long Id { get; set; }
    public int ProductId { get; set; }
    public Guid? RecipientId { get; set; }
    public DateOnly? RaisedOn { get; set; }
}
