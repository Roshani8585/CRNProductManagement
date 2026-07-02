namespace CRNProductManagement.Application.DTOs.Product;

public class ProductResponse
{
    public int Id { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}