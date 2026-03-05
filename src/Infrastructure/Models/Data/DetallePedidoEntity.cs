namespace FoodCampus.Infrastructure.Models.Data;

/// <summary>
/// Infrastructure Entity for [Detalle de Pedido] table.
/// </summary>
public partial class DetallePedidoEntity(int idDetalle, int idPedido, int idPlatillo, int cantidad, decimal subtotal)
{
    public int IdDetalle { get; init; } = idDetalle;
    
    public int IdPedido { get; init; } = idPedido;

    public int IdPlatillo { get; init; } = idPlatillo;

    public int Cantidad { get; set; } = cantidad;

    public decimal Subtotal { get; set; } = subtotal;
}
