using Khalti.PaymentSdk.AspNetCore.Endpoints;
using Khalti.PaymentSdk.DependencyInjection;
using Khalti.Sample.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers & OpenAPI
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 1. Register Khalti Payment SDK via Configuration (reads from "Khalti" section in appsettings.json)
builder.Services.AddKhaltiPaymentSdk(builder.Configuration);

// 2. Register sample order repository (In production, replace with durable database like EF Core / PostgreSQL)
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();

// 3. Map Controller Routes
app.MapControllers();

// 4. Map the new comprehensive Khalti Route Group Minimal API suite
app.MapKhaltiPaymentEndpoints("/api/khalti");

// 5. Individual callback demonstration
app.MapKhaltiPaymentCallback("/api/minimal/callback");

app.MapGet("/", () => Results.Ok(new
{
    service = "Khalti.Sample.WebApi",
    status = "Running",
    environment = app.Configuration["Khalti:Environment"],
    endpoints = new[]
    {
        "POST /api/checkout/orders",
        "POST /api/checkout/orders/{id}/initiate",
        "GET /api/checkout/callback?pidx=...&status=Completed&amount=...",
        "POST /api/checkout/orders/{id}/refund",
        "GET /api/checkout/orders/{id}",
        "POST /api/khalti/initiate",
        "POST /api/khalti/checkout",
        "GET /api/khalti/callback?pidx=...",
        "GET /api/khalti/lookup/{pidx}",
        "GET /api/khalti/banks",
        "POST /api/khalti/refund"
    }
}));

app.Run();

public partial class Program { }
