using CRNProductManagement.Application.DTOs.Item;

public class CreateProductRequest
{
    public string ProductName { get; set; }
        = string.Empty;

    public List<ItemRequest> Items { get; set; }
        = new();
}