using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UTILITY.Market.Core.Interfaces.Data;
using UTILITY.Market.Core.Repositories;
using UTILITY.Market.Core.UseCases;
using UTILITY.Market.Core.Entities;
using UTILITY.Market.Infrastructure.Data;
using UTILITY.Market.Infrastructure.Repositories;

var builder = Host.CreateApplicationBuilder(args);

// Configuración de archivos
builder.Configuration.SetBasePath(AppContext.BaseDirectory);
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Configuration.AddUserSecrets<Program>();

// 1. Registro de Infraestructura
builder.Services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

// 2. Registro de Casos de Uso
builder.Services.AddScoped<IProductUseCase, ProductUseCase>();
builder.Services.AddScoped<ISaleUseCase, SaleUseCase>();
builder.Services.AddScoped<ILowStockAlertUseCase, LowStockAlertUseCaseImpl>();
builder.Services.AddScoped<IFetchSalesByFilterUseCase, FetchSalesByFilterUseCase>();

var host = builder.Build();

Console.Clear();
Console.WriteLine("""
    ╔══════════════════════════════════════════════════════╗
    ║          UTILITY MARKET - SISTEMA DE GESTIÓN         ║
    ║             .NET 10 + C# 14 + NATIVE AOT             ║
    ╚══════════════════════════════════════════════════════╝
    """);

bool exit = false;
while (!exit)
{
    Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
    Console.WriteLine("1. Listar Productos");
    Console.WriteLine("2. Registrar Nuevo Producto");
    Console.WriteLine("3. Realizar Venta (Demo)");
    Console.WriteLine("4. Ver Historial de Ventas (24h)");
    Console.WriteLine("5. Consultar Ventas por Fecha (Filtro)");
    Console.WriteLine("6. Alertas de Stock Bajo");
    Console.WriteLine("7. Registrar Nuevo Cliente");
    Console.WriteLine("8. Salir");
    Console.Write("\nSeleccione una opción: ");

    var option = Console.ReadLine();

    using var scope = host.Services.CreateScope();
    var productUseCase = scope.ServiceProvider.GetRequiredService<IProductUseCase>();
    var saleUseCase = scope.ServiceProvider.GetRequiredService<ISaleUseCase>();
    var lowStockUseCase = scope.ServiceProvider.GetRequiredService<ILowStockAlertUseCase>();
    var fetchSalesUseCase = scope.ServiceProvider.GetRequiredService<IFetchSalesByFilterUseCase>();
    var customerRepo = scope.ServiceProvider.GetRequiredService<ICustomerRepository>();

    try 
    {
        switch (option)
        {
            case "1":
                await ListarProductos(productUseCase);
                break;
            case "2":
                await RegistrarProducto(productUseCase);
                break;
            case "3":
                await ProcesarVentaDemo(productUseCase, saleUseCase, customerRepo);
                break;
            case "4":
                await VerHistorial(saleUseCase);
                break;
            case "5":
                await ConsultarVentasPorFecha(fetchSalesUseCase);
                break;
            case "6":
                await MostrarAlertasStock(lowStockUseCase);
                break;
            case "7":
                await RegistrarCliente(customerRepo);
                break;
            case "8":
                exit = true;
                break;
            default:
                Console.WriteLine("⚠️ Opción no válida.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ ERROR: {ex.Message}");
    }
}

async Task ListarProductos(IProductUseCase useCase)
{
    Console.WriteLine("\n--- CATÁLOGO DE PRODUCTOS ---");
    Console.WriteLine("{0,-5} {1,-30} {2,-15} {3,-10} {4,-10}", "ID", "Nombre", "SKU", "Precio", "Stock");
    Console.WriteLine(new string('-', 75));

    await foreach (var p in useCase.ListAllAsync())
    {
        Console.WriteLine("{0,-5} {1,-30} {2,-15} {3,10:C} {4,10}", p.ProductoId, p.Nombre, p.SKU, p.Precio, p.Stock);
    }
}

async Task RegistrarProducto(IProductUseCase useCase)
{
    Console.WriteLine("\n--- REGISTRO DE PRODUCTO ---");
    Console.Write("Nombre: "); string nombre = Console.ReadLine() ?? "";
    Console.Write("SKU: "); string sku = Console.ReadLine() ?? "";
    Console.Write("Marca: "); string marca = Console.ReadLine() ?? "";
    Console.Write("Precio: "); decimal.TryParse(Console.ReadLine(), out decimal precio);
    Console.Write("Stock Inicial: "); int.TryParse(Console.ReadLine(), out int stock);

    var nuevo = new Product(0, nombre, sku) { Marca = marca, Precio = precio, Stock = stock };
    int id = await useCase.RegisterProductAsync(nuevo);
    Console.WriteLine($"✅ Producto registrado con ID: {id}");
}

async Task ProcesarVentaDemo(IProductUseCase pUseCase, ISaleUseCase sUseCase, ICustomerRepository cRepo)
{
    Console.WriteLine("\n--- PROCESAR VENTA ---");
    
    // Opcional: Asociar un cliente
    Console.Write("Email del cliente (opcional, presione Enter para saltar): ");
    string email = Console.ReadLine() ?? "";
    Customer? cliente = null;
    if (!string.IsNullOrWhiteSpace(email))
    {
        cliente = await cRepo.GetByEmailAsync(email);
        if (cliente == null) Console.WriteLine("⚠️ Cliente no encontrado. Se procesará como venta al público general.");
        else Console.WriteLine($"👤 Cliente: {cliente.FullName}");
    }

    Console.Write("Ingrese ID del producto: ");
    if (!int.TryParse(Console.ReadLine(), out int pid)) return;
    
    // Uso de GetById para ser más eficiente
    var prod = await pUseCase.GetByIdAsync(pid);

    if (prod == null) 
    { 
        Console.WriteLine("❌ Producto no encontrado."); 
        return; 
    }

    Console.WriteLine($"📦 Producto: {prod.Nombre} (Stock: {prod.Stock})");
    Console.Write("Cantidad a vender: ");
    if (!int.TryParse(Console.ReadLine(), out int cant)) return;

    // Generación de Folio elegante: V-yyyyMMdd-Random
    string folio = $"V-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";
    var venta = new Sale(folio);
    
    try 
    {
        venta.AgregarDetalle(prod, cant);
        int vid = await sUseCase.ProcessSaleAsync(venta);
        Console.WriteLine($"\n✅ VENTA EXITOSA");
        Console.WriteLine($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        Console.WriteLine($"Folio: {venta.Folio}");
        Console.WriteLine($"ID Transacción: {vid}");
        Console.WriteLine($"Total: {venta.TotalVenta:C}");
        Console.WriteLine($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ ERROR AL PROCESAR: {ex.Message}");
    }
}

async Task VerHistorial(ISaleUseCase useCase)
{
    Console.WriteLine("\n--- HISTORIAL DE VENTAS (ÚLTIMAS 24H) ---");
    var inicio = DateTime.Now.AddDays(-1);
    var fin = DateTime.Now;

    await foreach (var v in useCase.GetHistoryAsync(inicio, fin))
    {
        Console.WriteLine($"Folio: {v.Folio} | Fecha: {v.FechaVenta} | Total: {v.TotalVenta:C}");
    }
}

async Task ConsultarVentasPorFecha(IFetchSalesByFilterUseCase useCase)
{
    Console.WriteLine("\n--- CONSULTA DE VENTAS POR FECHA ---");
    Console.Write("Fecha Inicio (yyyy-MM-dd): ");
    if (!DateTime.TryParse(Console.ReadLine(), out DateTime inicio)) return;
    
    Console.Write("Fecha Fin (yyyy-MM-dd): ");
    if (!DateTime.TryParse(Console.ReadLine(), out DateTime fin)) return;

    Console.WriteLine("\n{0,-20} {1,-25} {2,10}", "Folio", "Fecha", "Monto Total");
    Console.WriteLine(new string('-', 60));

    var filter = new SaleFilter(inicio, fin.AddDays(1).AddSeconds(-1));
    await foreach (var v in useCase.ExecuteAsync(filter))
    {
        Console.WriteLine("{0,-20} {1,-25} {2,10:C}", v.Folio, v.FechaVenta, v.TotalVenta);
    }
}

async Task MostrarAlertasStock(ILowStockAlertUseCase useCase)
{
    Console.Write("\nUmbral de alerta (Ej. 5): ");
    if (!int.TryParse(Console.ReadLine(), out int threshold)) threshold = 5;

    Console.WriteLine("\n--- ALERTAS DE STOCK BAJO ---");
    Console.WriteLine("{0,-30} {1,-10}", "Producto", "Stock");
    Console.WriteLine(new string('-', 40));

    bool found = false;
    await foreach (var p in useCase.GetLowStockProductsAsync(threshold))
    {
        found = true;
        Console.WriteLine("{0,-30} {1,-10}", p.Nombre, p.Stock);
    }

    if (!found) Console.WriteLine("✅ No hay alertas de stock bajo.");
}

async Task RegistrarCliente(ICustomerRepository repo)
{
    Console.WriteLine("\n--- REGISTRO DE CLIENTE ---");
    Console.Write("Nombre Completo: "); string nombre = Console.ReadLine() ?? "";
    Console.Write("Email: "); string email = Console.ReadLine() ?? "";

    try 
    {
        var nuevo = new Customer(0, nombre, email);
        int id = await repo.AddAsync(nuevo);
        Console.WriteLine($"✅ Cliente registrado con ID: {id}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ ERROR: {ex.Message}");
    }
}