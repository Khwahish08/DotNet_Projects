using ECommerceCompanyDataAccessLayer.Data;
using ECommerceCompanyDataAccessLayer.DataTransferObjects;
using ECommerceCompanyDataAccessLayer.Enums;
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

        public decimal GetSalesByCategory(ProductCategory category)
        {
            return _context.OrderItems
                .Join(_context.Products,
                      orderItem => orderItem.ProductId,
                      product => product.ProductId,
                      (orderItem, product) => new { orderItem, product })
                .Where(x => x.product.Category == category)
                .Sum(x => x.orderItem.Quantity * x.product.Price);
        }

        public decimal GetSalesByProduct(int productId)
        {
            return _context.OrderItems
                .Where(orderItem => orderItem.ProductId == productId)
                .Join(_context.Products,
                      orderItem => orderItem.ProductId,
                      product => product.ProductId,
                      (orderItem, product) => orderItem.Quantity * product.Price)
                .Sum();
        }

        public decimal GetSalesByLocation(string city)
        {
            return _context.Orders
                .Where(order => order.ShippingCity == city)
                .Sum(order => order.TotalAmount);
        }

        public List<PopularProductViewModel> GetMostPopularProducts()
        {
            return _context.OrderItems
                .Join(_context.Orders,
                      orderItem => orderItem.OrderId,
                      order => order.OrderId,
                      (orderItem, order) => new { orderItem, order })
                .Join(_context.Products,
                      x => x.orderItem.ProductId,
                      product => product.ProductId,
                      (x, product) => new { product, x.order })
                .GroupBy(x => x.product.ProductName)
                .Select(productGroup => new PopularProductViewModel
                {
                    ProductName = productGroup.Key,
                    CustomerCount = productGroup.Select(x => x.order.CustomerId).Distinct().Count()
                })
                .OrderByDescending(x => x.CustomerCount)
                .Take(5)
                .ToList();
        }

        public List<TopProductViewModel> GetTopSellingProducts()
        {
            return _context.OrderItems
                .Join(_context.Products,
                      orderItem => orderItem.ProductId,
                      product => product.ProductId,
                      (orderItem, product) => new { orderItem, product })
                .GroupBy(item => item.product.ProductName)
                .Select(productGroup => new TopProductViewModel
                {
                    ProductName = productGroup.Key,
                    TotalSales = productGroup.Sum(x => x.orderItem.Quantity * x.product.Price)
                })
                .OrderByDescending(x => x.TotalSales)
                .Take(5)
                .ToList();
        }

        public List<CategoryTopProductViewModel> GetTopProductPerCategory()
        {
            var productTotals = _context.OrderItems
                .Join(_context.Products,
                      orderItem => orderItem.ProductId,
                      product => product.ProductId,
                      (orderItem, product) => new
                      {
                          product.Category,
                          product.ProductName,
                          orderItem.Quantity
                      })
                .GroupBy(item => new { item.Category, item.ProductName })
                .Select(productGroup => new
                {
                    Category = productGroup.Key.Category,
                    ProductName = productGroup.Key.ProductName,
                    TotalQuantity = productGroup.Sum(p => p.Quantity)
                });

            var maxQuantityPerCategory = productTotals
                .GroupBy(total => total.Category)
                .Select(categoryGroup => new
                {
                    Category = categoryGroup.Key,
                    MaxQuantity = categoryGroup.Max(p => p.TotalQuantity)
                });

            var result = productTotals
                .Join(maxQuantityPerCategory,
                      productTotal => new { productTotal.Category, productTotal.TotalQuantity },
                      categoryMax => new { categoryMax.Category, TotalQuantity = categoryMax.MaxQuantity },
                      (productTotal, categoryMax) => new CategoryTopProductViewModel
                      {
                          Category = productTotal.Category,
                          ProductName = productTotal.ProductName,
                          TotalQuantity = productTotal.TotalQuantity
                      })
                .ToList();

            return result;
        }


    }
}
