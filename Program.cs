using FoodCampus.Application.UseCases;
using FoodCampus.Core.Repositories;
using FoodCampus.Core.UseCases;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

// Configuration
const string connectionString = "Data Source=desarrollador_utm_scr.mssql.somee.com;Initial Catalog=desarrollador_utm_scr;User ID=Themois89_SQLLogin_1;Password=2t6ptp6ep7;TrustServerCertificate=True;";

// Service Collection setup
var services = new ServiceCollection();

// Repositories
services.AddScoped<IRestaurantRepository>(_ => new RestaurantRepository(connectionString));
services.AddScoped<IOrderRepository>(_ => new OrderRepository(connectionString));

// Use Cases
services.AddScoped<IGetAllRestaurantsUseCase, GetAllRestaurantsUseCaseImpl>();
services.AddScoped<IGetOrderByIdUseCase, GetOrderByIdUseCaseImpl>();
services.AddScoped<ICreateOrderUseCase, CreateOrderUseCaseImpl>();
services.AddScoped<ICreateRestaurantUseCase, CreateRestaurantUseCaseImpl>();

var serviceProvider = services.BuildServiceProvider();

// Main Menu Loop
bool exit = false;
while (!exit)
{
    Console.Clear();
    Console.WriteLine("""
        =========================================
               FOOD CAMPUS - ADMINISTRATION
        =========================================
        1. List All Restaurants
        2. View Order by ID
        3. Create New Order
        4. Create New Restaurant
        5. Exit
        =========================================
        """);
    Console.Write("Select an option: ");
    
    var choice = Console.ReadLine();
    
    using var scope = serviceProvider.CreateScope();
    
    switch (choice)
    {
        case "1":
            await ListRestaurants(scope.ServiceProvider.GetRequiredService<IGetAllRestaurantsUseCase>());
            break;
        case "2":
            await ViewOrderById(scope.ServiceProvider.GetRequiredService<IGetOrderByIdUseCase>());
            break;
        case "3":
            await CreateNewOrder(scope.ServiceProvider.GetRequiredService<ICreateOrderUseCase>());
            break;
        case "4":
            await CreateNewRestaurant(scope.ServiceProvider.GetRequiredService<ICreateRestaurantUseCase>());
            break;
        case "5":
            exit = true;
            break;
        default:
            Console.WriteLine("Invalid option. Press any key to continue...");
            Console.ReadKey();
            break;
    }
}

async Task ListRestaurants(IGetAllRestaurantsUseCase useCase)
{
    Console.Clear();
    Console.WriteLine("--- RESTAURANTS LIST ---");
    Console.WriteLine(string.Format("{0,-3} | {1,-30} | {2,-20} | {3,-10} | {4,-10}", "ID", "Name", "Specialty", "Opens", "Closes"));
    Console.WriteLine(new string('-', 85));

    try
    {
        await foreach (var restaurant in useCase.ExecuteAsync())
        {
            Console.WriteLine(string.Format("{0,-3} | {1,-30} | {2,-20} | {3,-10} | {4,-10}", 
                restaurant.Id, 
                restaurant.Name.Length > 30 ? restaurant.Name[..27] + "..." : restaurant.Name,
                restaurant.Specialty.Length > 20 ? restaurant.Specialty[..17] + "..." : restaurant.Specialty,
                restaurant.OpeningTime,
                restaurant.ClosingTime));
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    Console.WriteLine("\nPress any key to return to menu...");
    Console.ReadKey();
}

async Task ViewOrderById(IGetOrderByIdUseCase useCase)
{
    Console.Clear();
    Console.WriteLine("--- VIEW ORDER BY ID ---");
    Console.Write("Enter Order ID: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID. Press any key to return...");
        Console.ReadKey();
        return;
    }

    try
    {
        var order = await useCase.ExecuteAsync(id);
        if (order == null)
        {
            Console.WriteLine($"Order with ID {id} not found.");
        }
        else
        {
            Console.WriteLine($"""
                Order ID:      {order.Id}
                User ID:       {order.UserId}
                Date:          {order.OrderDate}
                Shipping Cost: {order.ShippingCost:C}
                Total Amount:  {order.TotalAmount:C}
                Total Items:   {order.TotalItems}
                
                Details:
                ---------------------------------------------------------
                {"Dish ID",-10} | {"Quantity",-10} | {"Subtotal",-15}
                ---------------------------------------------------------
                """);
            foreach (var detail in order.Details)
            {
                Console.WriteLine($"{detail.DishId,-10} | {detail.Quantity,-10} | {detail.Subtotal,-15:C}");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    Console.WriteLine("\nPress any key to return to menu...");
    Console.ReadKey();
}

async Task CreateNewOrder(ICreateOrderUseCase useCase)
{
    Console.Clear();
    Console.WriteLine("--- CREATE NEW ORDER ---");
    
    Console.Write("User ID: ");
    if (!int.TryParse(Console.ReadLine(), out int userId)) return;

    Console.Write("Shipping Cost: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal shipping)) return;

    var order = new Order(0, userId, DateTime.Now, shipping);

    bool addingDetails = true;
    while (addingDetails)
    {
        Console.WriteLine("\nAdding Order Detail:");
        Console.Write("Dish ID: ");
        if (!int.TryParse(Console.ReadLine(), out int dishId)) break;

        Console.Write("Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int qty)) break;

        Console.Write("Price/Subtotal: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal subtotal)) break;

        order.Details.Add(new OrderDetail(0, 0, dishId, qty, subtotal));

        Console.Write("Add another detail? (y/n): ");
        addingDetails = Console.ReadLine()?.ToLower() == "y";
    }

    if (order.Details.Count == 0)
    {
        Console.WriteLine("Order must have at least one detail. Aborting.");
        Console.ReadKey();
        return;
    }

    try
    {
        Console.WriteLine("\nSaving order...");
        int newId = await useCase.ExecuteAsync(order);
        Console.WriteLine($"Order created successfully! New Order ID: {newId}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    Console.WriteLine("\nPress any key to return to menu...");
    Console.ReadKey();
}

async Task CreateNewRestaurant(ICreateRestaurantUseCase useCase)
{
    Console.Clear();
    Console.WriteLine("--- CREATE NEW RESTAURANT ---");
    
    Console.Write("Name: ");
    string name = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(name)) return;

    Console.Write("Specialty: ");
    string specialty = Console.ReadLine() ?? "";

    Console.Write("Opening Time (HH:mm): ");
    if (!TimeOnly.TryParse(Console.ReadLine(), out TimeOnly opening)) return;

    Console.Write("Closing Time (HH:mm): ");
    if (!TimeOnly.TryParse(Console.ReadLine(), out TimeOnly closing)) return;

    var restaurant = new Restaurant(0, name, specialty, opening, closing);

    try
    {
        Console.WriteLine("\nSaving restaurant...");
        int newId = await useCase.ExecuteAsync(restaurant);
        Console.WriteLine($"Restaurant created successfully! New Restaurant ID: {newId}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    Console.WriteLine("\nPress any key to return to menu...");
    Console.ReadKey();
}
