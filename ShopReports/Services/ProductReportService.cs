using Microsoft.EntityFrameworkCore;
using ShopReports.Models;
using ShopReports.Reports;

namespace ShopReports.Services;

public class ProductReportService : IDisposable
{
    private readonly ShopContext shopContext;
    private bool isDisposed = false;

    public ProductReportService(ShopContext shopContext)
    {
        this.shopContext = shopContext;
    }

    public ProductCategoryReport GetProductCategoryReport()
    {
        var categoryRep = this.shopContext.Categories
            .Select(x => new ProductCategoryReportLine
            {
                CategoryId = x.Id,
                CategoryName = x.Name,
            })
            .OrderBy(x => x.CategoryName);

        return new ProductCategoryReport(categoryRep.ToList(), DateTime.Now);
    }

    public ProductReport GetProductReport()
    {
        var productRep = this.shopContext.Products
            .Select(x => new ProductReportLine
            {
                ProductId = x.Id,
                ProductTitle = x.Title.Title,
                Manufacturer = x.Manufacturer.Name,
                Price = x.UnitPrice,
            })
            .OrderByDescending(y => y.ProductTitle);

        return new ProductReport(productRep.ToList(), DateTime.Now);
    }

    public FullProductReport GetFullProductReport()
    {
        var fullPrRep = this.shopContext.Products
            .Select(x => new FullProductReportLine
            {
                ProductId = x.Id,
                Name = x.Title.Title,
                CategoryId = x.Title.CategoryId,
                Category = x.Title.Category.Name,
                Manufacturer = x.Manufacturer.Name,
                Price = x.UnitPrice,
            })
            .OrderBy(y => y.Name);

        return new FullProductReport(fullPrRep.ToList(), DateTime.Now);
    }

    public ProductTitleSalesRevenueReport GetProductTitleSalesRevenueReport()
    {
        var revenueRep = this.shopContext.OrderDetails
            .GroupBy(pr => pr.Product.Title.Title)
            .Select(x => new ProductTitleSalesRevenueReportLine
            {
                ProductTitleName = x.Key,
                SalesRevenue = x.Sum(unit => unit.PriceWithDiscount),
                SalesAmount = x.Sum(unit => unit.ProductAmount),
            })
            .OrderByDescending(y => y.SalesRevenue);

        return new ProductTitleSalesRevenueReport(revenueRep.ToList(), DateTime.Now);
    }

    public void Dispose()
    {
        this.Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!this.isDisposed)
        {
            if (disposing)
            {
                this.shopContext.Dispose();
            }

            this.isDisposed = true;
        }
    }
}
