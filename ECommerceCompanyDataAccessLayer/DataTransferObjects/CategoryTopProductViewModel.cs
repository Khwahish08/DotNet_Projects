using ECommerceCompanyDataAccessLayer.Enums;

namespace ECommerceCompanyDataAccessLayer.DataTransferObjects
{
    public class CategoryTopProductViewModel
    {
            public ProductCategory Category { get; set; }
            public string ProductName { get; set; }
            public int TotalQuantity { get; set; }
    }
}
