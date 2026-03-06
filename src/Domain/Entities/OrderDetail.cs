namespace FoodCampus.Domain.Entities;

/// <summary>
/// Domain Entity for Order Detail.
/// </summary>
public class OrderDetail(int id, int orderId, int dishId, string dishName, int quantity, decimal subtotal)
{
    public int Id { get; init; } = id;
    
    public int OrderId { get; init; } = orderId;
    
    public int DishId { get; init; } = dishId;

    public string DishName { get; set; } = dishName;
    
    public int Quantity 
    { 
        get; 
        set => field = value <= 0 ? throw new ArgumentException("Quantity must be greater than zero") : value; 
    } = quantity;

    public decimal Subtotal { get; set; } = subtotal;
}
