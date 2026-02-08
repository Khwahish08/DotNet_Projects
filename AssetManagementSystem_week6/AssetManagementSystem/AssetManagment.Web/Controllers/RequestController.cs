using AssetManagement.DTOs.Assets;
using AssetManagement.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AssetManagement.Controllers
{
    public class RequestController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly HttpClient _httpClient;

        public RequestController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
            _httpClient = _clientFactory.CreateClient("AssetAPI");
            _httpClient.BaseAddress = new Uri("https://localhost:5001/api/");
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        private void SetToken()
        {
            var token = HttpContext.Session.GetString("JWT");
            if (!string.IsNullOrEmpty(token))
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        // Admin: View all pending requests
        public async Task<IActionResult> Index()
        {
            SetToken();
            var response = await _httpClient.GetAsync("assets/requests");

            if (!response.IsSuccessStatusCode)
                return View("Error");

            var json = await response.Content.ReadAsStringAsync();
            var requests = JsonSerializer.Deserialize<List<AssetRequestDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(requests);
        }

        // Admin: Assign asset for a pending request
        [HttpPost]
        public async Task<IActionResult> Assign(string assetCode, string userEmail)
        {
            SetToken();
            var dto = new AssignAssetDto
            {
                AssetCode = assetCode,
                UserEmail = userEmail
            };

            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync("assets/assign", content);

            if (!response.IsSuccessStatusCode)
                TempData["Error"] = await response.Content.ReadAsStringAsync();
            else
                TempData["Success"] = "Asset assigned successfully!";

            return RedirectToAction("Index");
        }

        // Admin: View all assigned assets
        public async Task<IActionResult> AssignedAssets()
        {
            SetToken();
            var response = await _httpClient.GetAsync("assets/assigned");

            if (!response.IsSuccessStatusCode)
                return View("Error");

            var json = await response.Content.ReadAsStringAsync();
            var assignedAssets = JsonSerializer.Deserialize<List<AssignedAssetDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(assignedAssets);
        }

        // Admin: Unassign asset
        [HttpPost]
        public async Task<IActionResult> Unassign(string assetCode)
        {
            SetToken();
            var dto = new UnassignAssetDto { AssetCode = assetCode };
            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync("assets/unassign", content);

            if (!response.IsSuccessStatusCode)
                TempData["Error"] = await response.Content.ReadAsStringAsync();
            else
                TempData["Success"] = "Asset unassigned successfully!";

            return RedirectToAction("AssignedAssets");
        }
    }
}
