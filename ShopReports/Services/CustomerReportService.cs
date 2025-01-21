using Microsoft.EntityFrameworkCore;
using ShopReports.Models;
using ShopReports.Reports;

namespace ShopReports.Services;

public class CustomerReportService : IDisposable
{
    private readonly ShopContext shopContext;
    private bool disposed = false;

    public CustomerReportService(ShopContext shopContext)
    {
        this.shopContext = shopContext;
    }

    public CustomerSalesRevenueReport GetCustomerSalesRevenueReport()
    {
        var productRep = this.shopContext.OrderDetails
            .GroupBy(c => c.Order.CustomerId)
            .Where(k => k.Key != null)
            .Select(x => new CustomerSalesRevenueReportLine
            {
                CustomerId = (int)x.First().Order.CustomerId!,
                PersonFirstName = x.First().Order.Customer!.Person.FirstName,
                PersonLastName = x.First().Order.Customer!.Person.LastName,
                SalesRevenue = x.Sum(order => order.PriceWithDiscount),
            })
            .OrderByDescending(y => y.SalesRevenue);

        return new CustomerSalesRevenueReport(productRep.ToList(), DateTime.Now);
    }

    public void Dispose()
    {
        this.Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!this.disposed)
        {
            if (disposing)
            {
                this.shopContext.Dispose();
            }

            this.disposed = true;
        }
    }
}
