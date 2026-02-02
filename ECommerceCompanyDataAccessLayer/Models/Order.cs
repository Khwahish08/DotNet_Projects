using System.Runtime.InteropServices;

namespace ECommerceCompanyDataAccessLayer.Models
{
    public class Order
    {
        public int OrderId {  get; set; }
        public int CustomerId {  get; set; }
        public DateTime OrderDate {  get; set; }
        public string ShippingCity { get; set; }
        public decimal TotalAmount {  get; set; }

        public Customer Customer { get; set; }   
    }
}
