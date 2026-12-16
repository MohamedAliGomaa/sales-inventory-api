namespace SalesInventory.Application.Reports;

/// <summary>One row of the low-stock report: a product that needs restocking.</summary>
public class LowStockItemDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; }

    /// <summary>How many units are missing to reach the threshold.</summary>
    public int UnitsToReorder { get; set; }
}

/// <summary>Totals for a period: how much was sold, what it cost, and the profit.</summary>
public class SalesSummaryDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public int SalesCount { get; set; }
    public int ItemsSold { get; set; }
    public decimal Revenue { get; set; }
    public decimal Cost { get; set; }
    public decimal Profit { get; set; }
}

/// <summary>Profit for one product inside the period.</summary>
public class ProductProfitDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
    public decimal Cost { get; set; }
    public decimal Profit { get; set; }
}

/// <summary>One day of sales, used for the small chart on the dashboard.</summary>
public class DailySalesDto
{
    public DateTime Date { get; set; }
    public int SalesCount { get; set; }
    public decimal Revenue { get; set; }
    public decimal Profit { get; set; }
}
