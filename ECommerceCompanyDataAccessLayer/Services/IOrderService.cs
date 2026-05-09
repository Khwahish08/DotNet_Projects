using ECommerceCompanyDataAccessLayer.Models;
using ECommerceCompanyDataAccessLayer.DataTransferObjects;

namespace ECommerceCompanyDataAccessLayer.Services
{   
    public interface IOrderService
    {
        int CreateOrder(string username);
        void AddItem(int orderId, int productId, int quantity);

        List<OrderSummaryItem> GetOrderSummary(int orderId);
        bool ConfirmOrder(int orderId);
        public void RemoveItemFromCart(int orderId, int productId);

        List<Order> GetOrderHistory(string username);

        List<Order> GetAllOrders();
        List<Order> GetOrdersByCustomer(int customerId);
        List<string> GetAllOrderCities();
    }

}
