namespace FoodCampus.Domain.Entities;

/// <summary>
/// Domain Entity for Restaurant.
/// </summary>
public class Restaurant(int id, string name, string specialty, TimeOnly openingTime, TimeOnly closingTime)
{
    public int Id { get; init; } = id;
    
    public string Name 
    { 
        get; 
        set => field = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Name cannot be empty") : value; 
    } = name;

    public string Specialty { get; set; } = specialty;

    public TimeOnly OpeningTime { get; set; } = openingTime;

    public TimeOnly ClosingTime { get; set; } = closingTime;

    public List<MenuItem> Menu { get; set; } = [];
}
