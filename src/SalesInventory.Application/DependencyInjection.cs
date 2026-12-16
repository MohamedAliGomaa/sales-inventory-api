using Microsoft.Extensions.DependencyInjection;
using SalesInventory.Application.Categories;
using SalesInventory.Application.Customers;
using SalesInventory.Application.Products;
using SalesInventory.Application.Purchases;
using SalesInventory.Application.Reports;
using SalesInventory.Application.Sales;
using SalesInventory.Application.Stock;
using SalesInventory.Application.Suppliers;

namespace SalesInventory.Application;

/// <summary>
/// One place where the Application layer tells the API which services exist.
/// Program.cs then calls builder.Services.AddApplication() and nothing else.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Scoped = one instance per HTTP request, which is what we want because
        // the services use the DbContext of that request.
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ISaleService, SaleService>();
        services.AddScoped<IPurchaseService, PurchaseService>();
        services.AddScoped<IStockService, StockService>();
        services.AddScoped<IReportService, ReportService>();

        return services;
    }
}
