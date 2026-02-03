using ECommerceCompanyDataAccessLayer.Data;
using ECommerceCompanyDataAccessLayer.DataTransferObjects;
using ECommerceCompanyDataAccessLayer.Models;
using ECommerceCompanyDataAccessLayer.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerceCompanyDataAccessLayer.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public int CreateOrder(string username)
        {
            var customer = _context.Customers.First(existingCustomer => existingCustomer.Userid == username);

            var order = new Order
            {
                CustomerId = customer.CustomerId,
                OrderDate = DateTime.Now,
                ShippingCity = customer.City,
                TotalAmount = 0
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            return order.OrderId;
        }

        public void AddItem(int orderId, int productId, int quantity)
        {
            if (quantity <= 0)
                return;

            var item = _context.OrderItems
                .FirstOrDefault(orderItem => orderItem.OrderId == orderId && orderItem.ProductId == productId);

            if (item == null)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = orderId,
                    ProductId = productId,
                    Quantity = quantity
                });
            }
            else
            {
                item.Quantity += quantity;
            }

            UpdateOrderTotal(orderId);
        }

        public List<OrderSummaryItem> GetOrderSummary(int orderId)
        {
            var summary =
                (from item in _context.OrderItems
                 join product in _context.Products
                     on item.ProductId equals product.ProductId
                 where item.OrderId == orderId
                 select new OrderSummaryItem
                 {
                     ProductId = product.ProductId,
                     ProductName = product.ProductName,
                     Quantity = item.Quantity,
                     Price = product.Price,
                     Subtotal = item.Quantity * product.Price
                 }).ToList();

            return summary;
        }

        public bool ConfirmOrder(int orderId)
        {
            var hasItems = _context.OrderItems.Any(orderItem => orderItem.OrderId == orderId);
            if (!hasItems)
                return false;

            var total = (from item in _context.OrderItems
                         join product in _context.Products
                         on item.ProductId equals product.ProductId
                         where item.OrderId == orderId
                         select item.Quantity * product.Price)
               .Sum();

            var order = _context.Orders.Find(orderId);
            if (order != null)
            {
                order.TotalAmount = total;
                _context.SaveChanges();
            }
            return true;
        }

        public List<Order> GetOrderHistory(string username)
        {
            var customer = _context.Customers.First(existingCustomer => existingCustomer.Userid == username);

            return _context.Orders
                .Where(order => order.CustomerId == customer.CustomerId)
                .OrderByDescending(order => order.OrderDate)
                .ToList();
        }

        public List<Order> GetAllOrders()
        {
            return _context.Orders
                .Include(order => order.Customer)
                .OrderByDescending(order => order.OrderDate)
                .ToList();
        }

        public List<Order> GetOrdersByCustomer(int customerId)
        {
            return _context.Orders
                .Where(order => order.CustomerId == customerId)
                .ToList();
        }

        public void RemoveItemFromCart(int orderId, int productId)
        {
            var item = _context.OrderItems
                .FirstOrDefault(orderItem => orderItem.OrderId == orderId && orderItem.ProductId == productId);

            if (item != null)
            {
                _context.OrderItems.Remove(item);
                UpdateOrderTotal(orderId);
            }
        }

        private void UpdateOrderTotal(int orderId)
        {
            var total = (from item in _context.OrderItems
                         join product in _context.Products
                         on item.ProductId equals product.ProductId
                         where item.OrderId == orderId
                         select item.Quantity * product.Price)
                        .Sum();

            var order = _context.Orders.Find(orderId);
            if (order != null)
            {
                order.TotalAmount = total;
                _context.SaveChanges();
            }
        }

        public List<string> GetAllOrderCities()
        {
            return _context.Orders
                .Select(o => o.ShippingCity)
                .Distinct()
                .ToList();
        }

        public List<ProductCategory> GetAllCategories()
        {
            return Enum.GetValues(typeof(ProductCategory))
                       .Cast<ProductCategory>()
                       .ToList();
        }
    }
}
