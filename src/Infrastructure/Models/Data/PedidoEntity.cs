namespace FoodCampus.Infrastructure.Models.Data;

/// <summary>
/// Infrastructure Entity for Pedido table.
/// </summary>
public partial class PedidoEntity(int idPedido, int idUsuario, DateTime fechaHora, decimal costoDeEnvio)
{
    public int IdPedido { get; init; } = idPedido;
    
    public int IdUsuario { get; init; } = idUsuario;

    public DateTime FechaHora { get; set; } = fechaHora;

    public decimal CostoDeEnvio { get; set; } = costoDeEnvio;
}
