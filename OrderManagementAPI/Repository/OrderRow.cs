namespace OrderManagementAPI.Repository;

internal class OrderRow
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string OrderDate { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
}

