using System.Collections.Generic;
using System.Linq;

namespace FoodCampus.Domain.Entities;

/// <summary>
/// Domain Entity for Order (Pedido).
/// </summary>
public class Order(int id, int userId, DateTime orderDate, decimal shippingCost)
{
    public int Id { get; init; } = id;
    
    public int UserId { get; init; } = userId;
    
    public DateTime OrderDate { get; init; } = orderDate;
    
    public decimal ShippingCost 
    { 
        get; 
        set => field = value < 0 ? 0 : value; 
    } = shippingCost;

    public List<OrderDetail> Details { get; set; } = [];

    /// <summary>
    /// Calculated Total Amount including shipping cost.
    /// </summary>
    public decimal TotalAmount => Details.Sum(d => d.Subtotal) + ShippingCost;
    
    /// <summary>
    /// Total Items in the order.
    /// </summary>
    public int TotalItems => Details.Sum(d => d.Quantity);
}
