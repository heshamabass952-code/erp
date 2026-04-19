namespace erp.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public ICollection<Sale>? Sales { get; set; }
    public ICollection<InventoryMovement>? Movements { get; set; }
}
