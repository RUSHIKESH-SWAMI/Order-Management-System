using BuildingBlocks.Domain;
using BuildingBlocks.Messaging;

namespace Orders.Domain;

public class Order : AggregateRoot
{
    public string CustomerName { get; private set; } = string.Empty;
    public string CustomerEmail { get; private set; } = string.Empty;
    public List<OrderLineItem> LineItems { get; private set; } = [];
    public decimal TotalAmount { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public string ShippingAddress { get; private set; } = string.Empty;

    public static Order Create(string customerName, string customerEmail, string shippingAddress)
    {
        return new Order
        {
            CustomerName = customerName,
            CustomerEmail = customerEmail,
            ShippingAddress = shippingAddress,
            CreatedAt = DateTime.UtcNow,
            Status = OrderStatus.Pending
        };
    }

    public void AddLineItem(string sku, string productName, int quantity, decimal unitPrice)
    {
        var lineItem = new OrderLineItem { Sku = sku, ProductName = productName, Quantity = quantity, UnitPrice = unitPrice };
        LineItems.Add(lineItem);
        RecalculateTotal();
    }

    public void RecalculateTotal()
    {
        TotalAmount = LineItems.Sum(li => li.Quantity * li.UnitPrice);
    }

    public void Confirm()
    {
        Status = OrderStatus.Confirmed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void InitiateShipping()
    {
        Status = OrderStatus.Shipping;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        Status = OrderStatus.Completed;
        UpdatedAt = DateTime.UtcNow;
    }
}

public class OrderLineItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Shipping = 2,
    Completed = 3,
    Cancelled = 4
}
