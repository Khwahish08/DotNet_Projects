using ECommerceCompanyDataAccessLayer.Data;
using ECommerceCompanyDataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceCompanyDataAccessLayer.Services
{
    public class ReportService : IReportService
    {
        private readonly AppDbContext _context;

        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        public decimal GetTotalSales()
        {
            return _context.Orders.Sum(order => order.TotalAmount);
        }

        public Product GetMostPopularProduct()
        {
            var mostPopular = (from item in _context.OrderItems
                               join product in _context.Products
                               on item.ProductId equals product.ProductId
                               group item by product into productGroup
                               orderby productGroup.Sum(orderItem => orderItem.Quantity) descending
                               select productGroup.Key)
                              .FirstOrDefault();

            return mostPopular;
        }

        public List<TopCustomerReport> GetTopCustomers()
        {
            return _context.Orders
                .Include(order => order.Customer)
                .GroupBy(order => order.Customer)
                .Select(customerGroup => new TopCustomerReport
                {
                    CustomerName = customerGroup.Key.Name,
                    TotalSpent = customerGroup.Sum(order => order.TotalAmount)
                })
                .OrderByDescending(report => report.TotalSpent)
                .Take(5)
                .ToList();
        }

        public decimal GetSalesByDateRange(DateTime start, DateTime end)
        {
            return _context.Orders
                .Where(order => order.OrderDate >= start && order.OrderDate <= end.Date.AddDays(1))
                .Sum(order => order.TotalAmount);
        }

        public List<Order> GetOrdersSortedByLocation()
        {
            return _context.Orders
                .OrderBy(order => order.ShippingCity)
                .ToList();
        }

        public List<CategorySalesReport> GetOrdersByCategory()
        {
            var result =
                from item in _context.OrderItems
                join product in _context.Products
                    on item.ProductId equals product.ProductId
                join order in _context.Orders
                    on item.OrderId equals order.OrderId
                group new { item, product } by product.Category into totalPrice
                select new CategorySalesReport
                {
                    Category = totalPrice.Key,
                    TotalSales = totalPrice.Sum(itemCount => itemCount.item.Quantity * itemCount.product.Price)
                };

            return result.ToList();
        }
    }
}
