namespace FoodCampus.Infrastructure.Models.Data;

/// <summary>
/// Infrastructure Entity for Restaurante table.
/// </summary>
public partial class RestauranteEntity(int id, string nombre, string? especialidad, TimeSpan horarioDeApertura, TimeSpan horarioDeCierre)
{
    public int Id { get; init; } = id;
    
    public string Nombre { get; set; } = nombre;

    public string? Especialidad { get; set; } = especialidad;

    public TimeSpan HorarioDeApertura { get; set; } = horarioDeApertura;

    public TimeSpan HorarioDeCierre { get; set; } = horarioDeCierre;

    public List<PlatilloEntity> Platillos { get; set; } = [];
}
