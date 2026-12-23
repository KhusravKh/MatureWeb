using Northwind.EntityModels;

namespace Northwind.UnitTests;

public class EntityModelTests
{
    [Fact]
    public void DataBaseConnectTest()
    {
        using var context = new NorthwindContext();
        Assert.True(context.Database.CanConnect());
    }
    
    [Fact]
    public void CategoryCountTest()
    {
        using var context = new NorthwindContext();
        var actual = context.Categories.Count();
        Assert.Equal(8, actual);
    }
    
    [Fact]
    public async Task ProductId1IsChaiTest()
    {
        await using var context = new NorthwindContext();
        var product = await context.Products.FindAsync(keyValues: 1);
        Assert.Equal("Chai", product?.ProductName);
    }
}