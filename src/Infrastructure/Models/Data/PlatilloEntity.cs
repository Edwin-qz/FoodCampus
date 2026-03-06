namespace FoodCampus.Infrastructure.Models.Data;

public class PlatilloEntity
{
    public int Id { get; set; }
    public int IdRestaurante { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Precio { get; set; }
}
