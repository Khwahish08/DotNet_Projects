using AssetManagementSystemWebApp.ApiModels.Asset;
using AssetManagementSystemWebApp.Services.Interfaces;
using AssetManagementSystemWebApp.ViewModels.Assets;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AssetManagementSystemWebApp.Services.Implementations
{
    public class AssetApiService : IAssetApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AssetApiService(HttpClient httpClient, IHttpContextAccessor accessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = accessor;
        }

        private void AddToken()
        {
            var token = _httpContextAccessor.HttpContext?
                .Session.GetString("JWToken");

            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<List<AssetViewModel>> GetAllAsync()
        {
            AddToken();

            var response = await _httpClient.GetAsync("assets");

            if (!response.IsSuccessStatusCode)
                return new List<AssetViewModel>();

            var data = await response
                .Content
                .ReadFromJsonAsync<List<AssetApiModel>>();

            return data!.Select(a => new AssetViewModel
            {
                AssetCode = a.AssetCode,
                AssetType = a.AssetType,
                Details = MapDetails(a.AssetType, a.Details)
            }).ToList();
        }

        public async Task<string?> CreateBookAsync(CreateBookViewModel model)
        {
            AddToken();

            var data = new BookDetailsApiModel
            {
                Name = model.Name,
                Author = model.Author,
                PublishDate = model.PublishDate
            };

            var request = new CreateAssetApiModel
            {
                AssetTypeId = 1,
                Details = data
            };

            var response = await _httpClient
                .PostAsJsonAsync<CreateAssetApiModel>("assets", request);

            if (!response.IsSuccessStatusCode)
               return null;
            
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string?> CreateHardwareAsync(CreateHardwareViewModel model)
        {
            AddToken();

            var data = new HardwareDetailsApiModel
            {
                Name = model.Name,
                Manufacturer = model.Manufacturer,
                WarrantyYears = model.WarrantyYears
            };

            var request = new CreateAssetApiModel
            {
                AssetTypeId = 2,
                Details = data
            };

            var response = await _httpClient
                .PostAsJsonAsync<CreateAssetApiModel>("assets", request);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string?> CreateSoftwareLicenseAsync(CreateSoftwareLicenseViewModel model)
        {
            AddToken();

            var data = new SoftwareDetailsApiModel
            {
                Name = model.Name,
                LicenseKey = model.LicenseKey,
                ExpiryDate = model.ExpiryDate
            };

            var request = new CreateAssetApiModel
            {
                AssetTypeId = 3,
                Details = data
            };

            var response = await _httpClient
                .PostAsJsonAsync<CreateAssetApiModel>("assets", request);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<bool> DeleteAsync(string assetCode)
        {
            AddToken();

            var response = await _httpClient
                .DeleteAsync($"assets/{assetCode}");

            return response.IsSuccessStatusCode;
        }

        public async Task<List<AssetViewModel>> GetAvailableAsync()
        {
            AddToken();

            var response = await _httpClient
                .GetAsync("assets/available");

            if (!response.IsSuccessStatusCode)
                return new List<AssetViewModel>();

            var data = await response
                .Content
                .ReadFromJsonAsync<List<AssetApiModel>>();

            return data!.Select(a => new AssetViewModel
            {
                AssetCode = a.AssetCode,
                AssetType = a.AssetType,
                Details = a.Details
            }).ToList();
        }

        public async Task<bool> UpdateBookAsync(UpdateBookViewModel model)
        {
            AddToken();

            var data = new UpdateBookDetailsApiModel
            {
                Name = model.Name,
                Author = model.Author,
                PublishDate = model.PublishDate
            };

            var request = new UpdateAssetApiModel
            {
                AssetCode = model.AssetCode,
                Details = data
            };

            var response = await _httpClient.PutAsJsonAsync("assets", request);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateHardwareAsync(UpdateHardwareViewModel model)
        {
            AddToken();

            var data = new UpdateHardwareDetailsApiModel
            {
                Name = model.Name,
                Manufacturer = model.Manufacturer,
                WarrantyYears = model.WarrantyYears
            };

            var request = new UpdateAssetApiModel
            {
                AssetCode = model.AssetCode,
                Details = data
            };

            var response = await _httpClient.PutAsJsonAsync("assets", request);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateSoftwareAsync(UpdateSoftwareLicenseViewModel model)
        {
            AddToken();

            var data = new UpdateSoftwareDetailsApiModel
            {
                Name = model.Name,
                LicenseKey = model.LicenseKey,
                ExpiryDate = model.ExpiryDate
            };

            var request = new UpdateAssetApiModel
            {
                AssetCode = model.AssetCode,
                Details = data
            };

            var response = await _httpClient.PutAsJsonAsync("assets", request);

            return response.IsSuccessStatusCode;
        }

        public async Task<List<AssetViewModel>> SearchByNameAsync(string name)
        {
            AddToken();

            var response = await _httpClient
                .GetAsync($"assets/search?name={Uri.EscapeDataString(name)}");

            if (!response.IsSuccessStatusCode)
                return new List<AssetViewModel>();

            var data = await response
                .Content
                .ReadFromJsonAsync<List<AssetApiModel>>();

            return data!.Select(a => new AssetViewModel
            {
                AssetCode = a.AssetCode,
                AssetType = a.AssetType,
                Details = a.Details
            }).ToList();
        }

        public async Task<AssetViewModel?> GetByCodeAsync(string assetCode)
        {
            AddToken();

            var response = await _httpClient.GetAsync($"assets/{assetCode}");
            if (!response.IsSuccessStatusCode) return null;

            var data = await response.Content.ReadFromJsonAsync<AssetApiModel>();
            if (data == null) return null;

            var detailsVm = MapToViewModel(MapDetails(data.AssetType, data.Details));

            return new AssetViewModel
            {
                AssetCode = data.AssetCode,
                AssetType = data.AssetType,
                Details = detailsVm
            };
        }

        private object? MapDetails(string assetType, object details)
        {
            if (details == null)
                return null;

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            if (details is JsonElement element)
            {
                return assetType switch
                {
                    "Book" => element.Deserialize<BookDetailsApiModel>(options),
                    "Hardware" => element.Deserialize<HardwareDetailsApiModel>(options),
                    "SoftwareLicense" => element.Deserialize<SoftwareDetailsApiModel>(options),
                    _ => null
                };
            }

            return assetType switch
            {
                "Book" => details as BookDetailsApiModel,
                "Hardware" => details as HardwareDetailsApiModel,
                "SoftwareLicense" => details as SoftwareDetailsApiModel,
                _ => null
            };
        }


        private object MapToViewModel(object details)
        {
            return details switch
            {
                BookDetailsApiModel b => new BookDetailsViewModel
                {
                    Name = b.Name,
                    Author = b.Author,
                    PublishDate = b.PublishDate
                },
                HardwareDetailsApiModel h => new HardwareDetailsViewModel
                {
                    Name = h.Name,
                    Manufacturer = h.Manufacturer,
                    WarrantyYears = h.WarrantyYears
                },
                SoftwareDetailsApiModel s => new SoftwareDetailsViewModel
                {
                    Name = s.Name,
                    LicenseKey = s.LicenseKey,
                    ExpiryDate = s.ExpiryDate
                },
                _ => null
            };
        }



    }
}
