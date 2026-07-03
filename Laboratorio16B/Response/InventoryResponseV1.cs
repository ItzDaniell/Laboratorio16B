using Laboratorio16B.Models;

namespace Laboratorio16B.Response;

public class InventoryResponse
{
    public int TotalProducts { get; set; }
    public List<Product> Products { get; set; } = new();

}
