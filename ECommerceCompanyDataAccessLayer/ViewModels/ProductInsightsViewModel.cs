using ECommerceCompanyDataAccessLayer.DataTransferObjects;

namespace ECommerceCompanyDataAccessLayer.ViewModels
{
    public class ProductInsightsViewModel
    {
        public List<PopularProductViewModel> MostPopularProducts { get; set; }
        public List<TopProductViewModel> TopSellingProducts { get; set; }
        public List<CategoryTopProductViewModel> TopProductPerCategory { get; set; }
    }

}
