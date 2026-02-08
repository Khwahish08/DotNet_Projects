using AssetManagement.DTOs.Assets;
using AssetManagement.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AssetManagement.Controllers
{
    public class AssetController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly HttpClient _httpClient;

        public AssetController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
            _httpClient = _clientFactory.CreateClient("AssetAPI");
            _httpClient.BaseAddress = new Uri("https://localhost:7287");
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        private void SetToken()
        {
            var token = HttpContext.Session.GetString("JWT");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // List all assets
        public async Task<IActionResult> Index(string? searchKeyword)
        {
            SetToken();
            HttpResponseMessage response;

            if (!string.IsNullOrEmpty(searchKeyword))
            {
                response = await _httpClient.GetAsync($"assets/search?keyword={searchKeyword}");
            }
            else
            {
                response = await _httpClient.GetAsync("assets");
            }

            if (!response.IsSuccessStatusCode)
                return View("Error");

            var json = await response.Content.ReadAsStringAsync();

            if (!string.IsNullOrEmpty(searchKeyword))
            {
                var result = JsonSerializer.Deserialize<AssetSearchResultDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View("Search", result);
            }
            else
            {
                var assets = JsonSerializer.Deserialize<List<AssetResponseDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View(assets);
            }
        }

        // View asset details
        public async Task<IActionResult> Details(string assetCode)
        {
            SetToken();
            var response = await _httpClient.GetAsync($"assets/{assetCode}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var asset = JsonSerializer.Deserialize<AssetResponseDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(asset);
        }

   
        [HttpPost]
        public async Task<IActionResult> RequestAsset(string assetCode)
        {
            SetToken();
            var dto = new CreateAssetRequestDto { AssetCode = assetCode };
            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("assets/request", content);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = await response.Content.ReadAsStringAsync();
            }
            else
            {
                TempData["Success"] = "Asset requested successfully!";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MyAssets()
        {
            SetToken();
            var response = await _httpClient.GetAsync("assets/my-assets");
            if (!response.IsSuccessStatusCode) return View("Error");

            var json = await response.Content.ReadAsStringAsync();
            var assets = JsonSerializer.Deserialize<List<AssetResponseDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(assets);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateAssetDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            SetToken();

            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("assets", content);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = await response.Content.ReadAsStringAsync();
                return View(dto);
            }

            TempData["Success"] = "Asset added successfully!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> EditBook(string assetCode)
        {
            SetToken();
            var response = await _httpClient.GetAsync($"assets/{assetCode}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var asset = JsonSerializer.Deserialize<AssetResponseDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var dto = new UpdateBookDto
            {
                Name = asset!.Name,
                Author = asset.Author!,
                PublishDate = asset.PublishDate!.Value
            };

            ViewBag.AssetCode = asset.AssetCode;
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> EditBook(string assetCode, UpdateBookDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            SetToken();

            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            await _httpClient.PutAsync($"assets/book/{assetCode}", content);

            TempData["Success"] = "Book updated successfully!";
            return RedirectToAction("Index");
        }

  
        public async Task<IActionResult> EditHardware(string assetCode)
        {
            SetToken();
            var response = await _httpClient.GetAsync($"assets/{assetCode}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var asset = JsonSerializer.Deserialize<AssetResponseDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var dto = new UpdateHardwareDto
            {
                Name = asset!.Name,
                Manufacturer = asset.Manufacturer!,
                WarrantyYears = asset.WarrantyYears!.Value
            };

            ViewBag.AssetCode = asset.AssetCode;
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> EditHardware(string assetCode, UpdateHardwareDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            SetToken();

            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            await _httpClient.PutAsync($"assets/hardware/{assetCode}", content);

            TempData["Success"] = "Hardware updated successfully!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> EditSoftware(string assetCode)
        {
            SetToken();
            var response = await _httpClient.GetAsync($"assets/{assetCode}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var asset = JsonSerializer.Deserialize<AssetResponseDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var dto = new UpdateSoftwareDto
            {
                Name = asset!.Name,
                LicenseKey = asset.LicenseKey!,
                ExpiryDate = asset.ExpiryDate!.Value
            };

            ViewBag.AssetCode = asset.AssetCode;
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> EditSoftware(string assetCode, UpdateSoftwareDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            SetToken();

            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            await _httpClient.PutAsync($"assets/software/{assetCode}", content);

            TempData["Success"] = "Software updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string assetCode)
        {
            SetToken();
            await _httpClient.DeleteAsync($"assets/{assetCode}");
            TempData["Success"] = "Asset deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
