using FoodCampus.Application.UseCases;
using FoodCampus.Core.Repositories;
using FoodCampus.Core.UseCases;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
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
services.AddScoped<IGetAllOrdersUseCase, GetAllOrdersUseCaseImpl>();
services.AddScoped<ICreateOrderUseCase, CreateOrderUseCaseImpl>();
services.AddScoped<ICreateRestaurantUseCase, CreateRestaurantUseCaseImpl>();
services.AddScoped<IAddMenuItemUseCase, AddMenuItemUseCaseImpl>();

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
        3. List All Orders
        4. Create New Order
        5. Create New Restaurant
        6. Add Product to Restaurant Menu
        7. Initialize/Reset Menu Database (Fixed Missing Table)
        8. Exit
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
            await ListAllOrders(scope.ServiceProvider.GetRequiredService<IGetAllOrdersUseCase>());
            break;
        case "4":
            await CreateNewOrder(
                scope.ServiceProvider.GetRequiredService<ICreateOrderUseCase>(),
                scope.ServiceProvider.GetRequiredService<IGetAllRestaurantsUseCase>());
            break;
        case "5":
            await CreateNewRestaurant(scope.ServiceProvider.GetRequiredService<ICreateRestaurantUseCase>());
            break;
        case "6":
            await AddMenuItem(scope.ServiceProvider.GetRequiredService<IAddMenuItemUseCase>());
            break;
        case "7":
            await FoodCampus.Infrastructure.Repositories.DbInitializer.InitializeAsync(connectionString, "db-scripts/04_create_platillo_table.sql");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            break;
        case "8":
            exit = true;
            break;
        default:
            Console.WriteLine("Invalid option. Press any key to continue...");
            Console.ReadKey();
            break;
    }
}

async Task ListAllOrders(IGetAllOrdersUseCase useCase)
{
    Console.Clear();
    Console.WriteLine("--- ALL ORDERS LIST ---");
    Console.WriteLine(string.Format("{0,-5} | {1,-10} | {2,-20} | {3,-10} | {4,-10}", "ID", "User ID", "Date", "Total", "Items"));
    Console.WriteLine(new string('-', 65));

    try
    {
        await foreach (var order in useCase.ExecuteAsync())
        {
            Console.WriteLine(string.Format("{0,-5} | {1,-10} | {2,-20} | {3,-10:C} | {4,-10}", 
                order.Id, 
                order.UserId,
                order.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                order.TotalAmount,
                order.TotalItems));
            
            if (order.Details.Count > 0)
            {
                foreach (var detail in order.Details)
                {
                    Console.WriteLine($"      > {detail.DishName,-25} | Qty: {detail.Quantity,-3} | Subtotal: {detail.Subtotal,8:C}");
                }
                Console.WriteLine(new string(' ', 6) + new string('-', 40));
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

async Task AddMenuItem(IAddMenuItemUseCase useCase)
{
    Console.Clear();
    Console.WriteLine("--- ADD PRODUCT TO MENU ---");
    
    Console.Write("Restaurant ID: ");
    if (!int.TryParse(Console.ReadLine(), out int restaurantId)) return;

    Console.Write("Product Name: ");
    string name = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(name)) return;

    Console.Write("Description: ");
    string description = Console.ReadLine() ?? "";

    Console.Write("Price: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal price)) return;

    var menuItem = new MenuItem
    {
        RestaurantId = restaurantId,
        Name = name,
        Description = description,
        Price = price
    };

    try
    {
        Console.WriteLine("\nSaving product...");
        int newId = await useCase.ExecuteAsync(menuItem);
        Console.WriteLine($"Product added successfully! New Product ID: {newId}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    Console.WriteLine("\nPress any key to return to menu...");
    Console.ReadKey();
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
            
            if (restaurant.Menu != null && restaurant.Menu.Count > 0)
            {
                Console.WriteLine("    MENU:");
                foreach (var item in restaurant.Menu)
                {
                    Console.WriteLine($"      - {item.Name,-25} | {item.Price,8:C} | {item.Description}");
                }
                Console.WriteLine(new string(' ', 4) + new string('-', 81));
            }
            else
            {
                Console.WriteLine("    (No menu available)");
                Console.WriteLine(new string(' ', 4) + new string('-', 81));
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
                {"Dish Name",-30} | {"Quantity",-10} | {"Subtotal",-15}
                ---------------------------------------------------------
                """);
            foreach (var detail in order.Details)
            {
                Console.WriteLine($"{detail.DishName,-30} | {detail.Quantity,-10} | {detail.Subtotal,-15:C}");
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

async Task CreateNewOrder(ICreateOrderUseCase useCase, IGetAllRestaurantsUseCase restaurantsUseCase)
{
    Console.Clear();
    Console.WriteLine("--- CREATE NEW ORDER ---");

    Console.Write("Do you want to see the list of restaurants and their menus first? (y/n): ");
    if (Console.ReadLine()?.ToLower() == "y")
    {
        await foreach (var r in restaurantsUseCase.ExecuteAsync())
        {
            Console.WriteLine($"\n[{r.Id}] {r.Name} ({r.Specialty})");
            if (r.Menu.Count > 0)
            {
                foreach (var item in r.Menu)
                {
                    Console.WriteLine($"   - ID: {item.Id} | {item.Name} | {item.Price:C}");
                }
            }
        }
        Console.WriteLine("\n--- End of list ---\n");
    }
    
    Console.Write("User ID: ");
    if (!int.TryParse(Console.ReadLine(), out int userId)) return;

    Console.Write("Shipping Cost: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal shipping)) return;

    var order = new Order(0, userId, DateTime.Now, shipping);

    bool addingDetails = true;
    while (addingDetails)
    {
        Console.WriteLine("\n--- Adding Order Detail ---");
        Console.Write("Dish ID (from the menu list above): ");
        if (!int.TryParse(Console.ReadLine(), out int dishId))
        {
            Console.WriteLine("Invalid Dish ID.");
            continue;
        }

        Console.Write("Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
        {
            Console.WriteLine("Invalid Quantity. Must be > 0.");
            continue;
        }

        Console.Write("Price per unit: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal unitPrice) || unitPrice < 0)
        {
            Console.WriteLine("Invalid Price.");
            continue;
        }

        decimal subtotal = unitPrice * qty;
        order.Details.Add(new OrderDetail(0, 0, dishId, "", qty, subtotal));
        Console.WriteLine($"Added: {qty} x {unitPrice:C} = {subtotal:C}");

        Console.Write("\nAdd another detail? (y/n): ");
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
        Console.WriteLine("\nTotal Order Summary:");
        Console.WriteLine($"Subtotal: {order.Details.Sum(d => d.Subtotal):C}");
        Console.WriteLine($"Shipping: {order.ShippingCost:C}");
        Console.WriteLine($"Total:    {order.TotalAmount:C}");
        
        Console.Write("\nConfirm order creation? (y/n): ");
        if (Console.ReadLine()?.ToLower() != "y")
        {
            Console.WriteLine("Order cancelled.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("Saving order...");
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
