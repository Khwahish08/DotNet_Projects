using AssetManagement.DTOs.Assets;
using AssetManagement.DTOs.Requests;
using AssetManagment.Web.Services.Implementations;
using AssetManagment.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AssetManagement.Controllers
{
    public class AssetController : Controller
    {
        private readonly IAssetApiService _assetApiService;

        public AssetController(IAssetApiService assetApiService)
        {
            _assetApiService = assetApiService;
        }

        public IActionResult IndexForAdmin()
        {
            return View();
        }

        public IActionResult IndexForEmployee()
        {
            return View();
        }

        public async Task<IActionResult> ViewAssets()
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction("Login", "Account");
            }

            var assets = await _assetApiService.GetAssetsAsync(jwtToken);

            return View(assets);
        }

        public IActionResult SelectAssetTypeForAddingAsset()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RedirectToAddAsset(string assetType)
        {
            return assetType switch
            {
                "Book" => RedirectToAction("AddBook"),
                "Hardware" => RedirectToAction("AddHardware"),
                "Software" => RedirectToAction("AddSoftware"),
                _ => BadRequest()
            };
        }

        [HttpGet]
        public IActionResult AddBook()
        {
            return View(new CreateBookDto());
        }

        [HttpPost]
        public async Task<IActionResult> AddBook(CreateBookDto dto)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction("Login", "Account");
            }
            if (!ModelState.IsValid)
                return View(dto);

            await _assetApiService.AddBookAsync(dto, jwtToken);

            TempData["SuccessMessage"] = "Asset added successfully";

            return RedirectToAction("ViewAssets");
        }

        [HttpGet]
        public IActionResult AddHardware()
        {
            return View(new CreateHardwareDto());
        }

        [HttpPost]
        public async Task<IActionResult> AddHardware(CreateHardwareDto dto)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
                return View(dto);

            await _assetApiService.AddHardwareAsync(dto, jwtToken);

            TempData["SuccessMessage"] = "Asset added successfully";

            return RedirectToAction("ViewAssets");
        }

        [HttpGet]
        public IActionResult AddSoftware()
        {
            return View(new CreateSoftwareDto());
        }

        [HttpPost]
        public async Task<IActionResult> AddSoftware(CreateSoftwareDto dto)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(jwtToken))
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
                return View(dto);

            await _assetApiService.AddSoftwareAsync(dto, jwtToken);

            TempData["SuccessMessage"] = "Asset added successfully";

            return RedirectToAction("ViewAssets");
        }

        [HttpGet]
        public async Task<IActionResult> EditSoftware(string assetCode)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Auth");

            var software = await _assetApiService
                .GetSoftwareForEditAsync(assetCode, jwtToken);

            if (software == null)
                return NotFound();

            ViewBag.AssetCode = assetCode;
            return View(software);
        }

        [HttpPost]
        public async Task<IActionResult> EditSoftware(string assetCode, UpdateSoftwareDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AssetCode = assetCode;   
                return View(dto);
            }

            var jwtToken = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Auth");

            var success = await _assetApiService.UpdateSoftwareAsync(assetCode, dto, jwtToken);

            if (!success)
            {
                ModelState.AddModelError("", "Update failed");
                ViewBag.AssetCode = assetCode;   
                return View(dto);
            }

            TempData["SuccessMessage"] = "Asset updated successfully";
            return RedirectToAction("ViewAssets");
        }


        [HttpGet]
        public async Task<IActionResult> EditHardware(string assetCode)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Auth");

            var hardware = await _assetApiService
                .GetHardwareForEditAsync(assetCode, jwtToken);

            if (hardware == null)
                return NotFound();

            ViewBag.AssetCode = assetCode;
            return View(hardware);
        }

        [HttpPost]
        public async Task<IActionResult> EditHardware(string assetCode, UpdateHardwareDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AssetCode = assetCode;
                return View(dto);
            }

            var jwtToken = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Auth");

            var success = await _assetApiService.UpdateHardwareAsync(assetCode, dto, jwtToken);

            if (!success)
            {
                ModelState.AddModelError("", "Update failed");
                ViewBag.AssetCode = assetCode;
                return View(dto);
            }

            TempData["SuccessMessage"] = "Asset updated successfully";
            return RedirectToAction("ViewAssets");
        }

        [HttpGet]
        public async Task<IActionResult> EditBook(string assetCode)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Auth");

            var book = await _assetApiService.GetBookForEditAsync(assetCode, jwtToken);

            if (book == null)
                return NotFound();

            ViewBag.AssetCode = assetCode;
            return View(book);
        }

        [HttpPost]
        public async Task<IActionResult> EditBook(string assetCode, UpdateBookDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AssetCode = assetCode;
                return View(dto);
            }

            var jwtToken = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Auth");

            var success = await _assetApiService.UpdateBookAsync(assetCode, dto, jwtToken);

            if (!success)
            {
                ModelState.AddModelError("", "Update failed");
                ViewBag.AssetCode = assetCode;
                return View(dto);
            }

            TempData["SuccessMessage"] = "Asset updated successfully";
            return RedirectToAction("ViewAssets");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string assetCode)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Auth");

            var success = await _assetApiService.DeleteAssetAsync(assetCode, jwtToken);

            if (!success)
            {
                TempData["Error"] = "Delete failed";
                return RedirectToAction("ViewAssets");
            }

            TempData["Success"] = "Asset deleted successfully";
            return RedirectToAction("ViewAssets");
        }

        public async Task<IActionResult> Details(string assetCode, string assetType)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Account");

            switch (assetType)
            {
                case "Book":
                    var book = await _assetApiService.GetBookForEditAsync(assetCode, jwtToken);
                    if (book == null) return NotFound();
                    return View("BookDetails", book);  

                case "Hardware":
                    var hardware = await _assetApiService.GetHardwareForEditAsync(assetCode, jwtToken);
                    if (hardware == null) return NotFound();
                    return View("HardwareDetails", hardware); 

                case "SoftwareLicense":
                    var software = await _assetApiService.GetSoftwareForEditAsync(assetCode, jwtToken);
                    if (software == null) return NotFound();
                    return View("SoftwareDetails", software); 

                default:
                    return BadRequest();
            }
        }

        public async Task<IActionResult> AvailableAssets()
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Account");

            var assets = await _assetApiService.GetAvailableAssetsAsync(jwtToken);
            return View(assets);
        }

        public async Task<IActionResult> AssignedAssets()
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Account");

            try
            {
                var assignedAssets = await _assetApiService.GetAssignedAssetsForAdminAsync(jwtToken);
                return View(assignedAssets);
            }
            catch (HttpRequestException ex)
            {
                TempData["Error"] = "Failed to load assigned assets: " + ex.Message;
                return View(new List<AssignedAssetDto>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> UnassignAsset(string assetCode)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Account");

            try
            {
                var dto = new UnassignAssetDto { AssetCode = assetCode };
                var success = await _assetApiService.UnassignAssetAsync(dto, jwtToken);

                if (!success)
                {
                    TempData["Error"] = "Failed to unassign asset.";
                }
                else
                {
                    TempData["Success"] = $"Asset {assetCode} has been unassigned successfully.";
                }
            }
            catch (HttpRequestException ex)
            {
                TempData["Error"] = "API call failed: " + ex.Message;
            }

            return RedirectToAction("AssignedAssets"); 
        }

        [HttpGet]
        public async Task<IActionResult> Search(string keyword)
        {
            var jwtToken = HttpContext.Session.GetString("JWToken");

            var role = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrWhiteSpace(keyword))
            {
                if (role == "Admin")
                    return RedirectToAction("ViewAssets");
                else
                    return RedirectToAction("AvailableAssets");
            }

            if (string.IsNullOrEmpty(jwtToken))
                return RedirectToAction("Login", "Account");

            if (role == "Admin")
            {
                var assets = await _assetApiService.SearchAssetsForAdminAsync(keyword, jwtToken);
                return View("ViewAssets", assets);
            }
            else
            {
                var assets = await _assetApiService.SearchAssetsAsync(keyword, jwtToken);
                return View("AvailableAssets", assets);
            }
        }



    }
}
