using System.Runtime.CompilerServices;
using Wms.Api.Domain;
using Xunit;

namespace Wms.Tests;

public class UnitTest1
{
    [Fact]
    public void ReceiveStock_IncreaseQuantity()
    {
        var product = new Product("Sku-1", "Bolt",10);
        product.ReceiveStock(5);
        Assert.Equal(15,product.Quantity);
    }
    [Fact]
    public void Issuestock_DecreasesQuantity_WhenEnoughStock()
    {
        var product = new Product("SKU-1","Bolt", 10);
        product.Issuestock(4);
        Assert.Equal(6,product.Quantity);
    }
    [Fact]
    public void Issuestock_Throws_WhenStockIsInsufficient()
    {
        var product = new Product("SKU-1","Bolt",3);
        Assert.Throws<InvalidOperationException>(() => product.Issuestock(5));
    }
    [Fact]
    public void Issuestock_zeroOrNegative()
    {
        var product = new Product("SKU-1","Bolt",10);
        Assert.Throws<ArgumentOutOfRangeException>(() => product.ReceiveStock(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => product.ReceiveStock(-3));
    }
}