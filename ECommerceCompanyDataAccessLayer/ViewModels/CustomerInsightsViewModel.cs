using ECommerceCompanyDataAccessLayer.DataTransferObjects;

namespace ECommerceCompanyDataAccessLayer.ViewModels
{
    public class CustomerInsightsViewModel
    {
            public List<TopCustomerReport> TopCustomers { get; set; }
            public List<CustomerLocationViewModel> CustomersByLocation { get; set; }
    }

}
