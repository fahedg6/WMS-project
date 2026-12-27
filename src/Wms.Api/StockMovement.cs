namespace Wms.Api.Domain;
public class StockMovement
{
    // need id for receipt, productid, date and time, stock movement type, and quantity
    public Guid Id {get;private set;}
    public Guid ProductId {get; private set;}
    public StockMovementType Type {get; private set;}
    public int Quantity {get; private set;}
    public DateTime OccurredAtUtc {get;private set;}

    //we need product id, it can't be empty. stock movement type. and quantity, can't be negative or zero
    public StockMovement (Guid productId, StockMovementType type, int quantity)
    {
        if(productId == Guid.Empty)
        {
            throw new ArgumentException("Can't be empty",nameof(productId));
        }
        if(quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity),"Quantity must be greater than zero");
        }

        Id = Guid.NewGuid();
        ProductId = productId;    
        Type = type;
        Quantity = quantity;
        OccurredAtUtc = DateTime.UtcNow;
    }
}