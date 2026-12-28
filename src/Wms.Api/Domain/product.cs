
public class Product
{   public Guid Id {get;private set;} = Guid.NewGuid();
    public string Sku {get;private set;} = string.Empty;
    public string Name {get;private set;} = string.Empty;
    public int Quantity {get;private set;}
    public int ReorderLevel {get;private set;}

    protected Product() { }
    public Product (string sku, string name, int initialQuantity = 0, int reorderLevel = 0)
    {
        Sku = sku;
        Name = name;
        Quantity = initialQuantity;
        if(reorderLevel < 0)
        throw new ArgumentOutOfRangeException(nameof(reorderLevel),"Reorder level cannot be negative");
        ReorderLevel = reorderLevel;
    }
    public void ReceiveStock (int amount)
    {
        if(amount <= 0)
        throw new ArgumentOutOfRangeException(nameof(amount));
        Quantity += amount;
    }
    public void Issuestock(int amount)
    {
        if(amount <=0)
        throw new ArgumentOutOfRangeException(nameof(amount));
        if(amount>Quantity)
        throw new InvalidOperationException("Insufficient stock");
        Quantity -= amount;
    }
}