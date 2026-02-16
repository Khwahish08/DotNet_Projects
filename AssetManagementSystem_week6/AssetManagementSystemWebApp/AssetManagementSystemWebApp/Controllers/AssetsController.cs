using AssetManagementSystemWebApp.Services.Interfaces;
using AssetManagementSystemWebApp.ViewModels.Assets;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.MVC.Controllers
{
    public class AssetsController : Controller
    {
        private readonly IAssetApiService _service;

        public AssetsController(IAssetApiService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetAllAssets()
        {
            var assets = await _service.GetAllAsync();
            return View(assets);
        }

        public async Task<IActionResult> GetAvailableAssets()
        {
            var assets = await _service.GetAvailableAsync();
            return View(assets);
        }


        public IActionResult SelectType()
        {
            return View();
        }

        public IActionResult CreateBook()
        {
            var model = new CreateBookViewModel
            {
                PublishDate = DateTime.Today
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(CreateBookViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _service.CreateBookAsync(model);

            if (result == null)
            {
                ModelState.AddModelError("", "Failed to create asset");
                return View(model);
            }

            return RedirectToAction("GetAllAssets");
        }

        public IActionResult CreateHardware()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateHardware(CreateHardwareViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _service.CreateHardwareAsync(model);

            if (result == null)
            {
                ModelState.AddModelError("", "Failed to create asset");
                return View(model);
            }

            return RedirectToAction("GetAllAssets");
        }

        public IActionResult CreateSoftware()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateSoftware(CreateSoftwareLicenseViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _service.CreateSoftwareLicenseAsync(model);

            if (result == null)
            {
                ModelState.AddModelError("", "Failed to create asset");
                return View(model);
            }

            return RedirectToAction("GetAllAssets");
        }

        public async Task<IActionResult> Delete(string assetCode)
        {
            await _service.DeleteAsync(assetCode);
            return RedirectToAction("GetAllAssets");
        }

        public async Task<IActionResult> EditBook(string assetCode)
        {
            var asset = await _service.GetByCodeAsync(assetCode);

            if (asset == null || asset.Details is not BookDetailsViewModel bookDetails)
                return NotFound();

            var model = new UpdateBookViewModel
            {
                AssetCode = asset.AssetCode,
                Name = bookDetails.Name,
                Author = bookDetails.Author,
                PublishDate = bookDetails.PublishDate
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditBook(UpdateBookViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var success = await _service.UpdateBookAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", "Update failed.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Details updated successfully.";

            return RedirectToAction("GetAllAssets");
        }

        public async Task<IActionResult> EditHardware(string assetCode)
        {
            var asset = await _service.GetByCodeAsync(assetCode);

            if (asset == null || asset.Details is not HardwareDetailsViewModel hardwareDetails)
                return NotFound();

            var model = new UpdateHardwareViewModel
            {
                AssetCode = asset.AssetCode,
                Name = hardwareDetails.Name,
                Manufacturer = hardwareDetails.Manufacturer,
                WarrantyYears = hardwareDetails.WarrantyYears
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditHardware(UpdateHardwareViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var success = await _service.UpdateHardwareAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", "Update failed.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Details updated successfully.";

            return RedirectToAction("GetAllAssets");
        }

        public async Task<IActionResult> EditSoftware(string assetCode)
        {
            var asset = await _service.GetByCodeAsync(assetCode);

            if (asset == null || asset.Details is not SoftwareDetailsViewModel softwareDetails)
                return NotFound();

            var model = new UpdateSoftwareLicenseViewModel
            {
                AssetCode = asset.AssetCode,
                Name = softwareDetails.Name,
                LicenseKey = softwareDetails.LicenseKey,
                ExpiryDate = softwareDetails.ExpiryDate
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditSoftware(UpdateSoftwareLicenseViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var success = await _service.UpdateSoftwareAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", "Update failed.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Details updated successfully.";

            return RedirectToAction("GetAllAssets");
        }

        public async Task<IActionResult> ViewDetails(string assetCode)
        {
            if (string.IsNullOrEmpty(assetCode))
                return NotFound();

            var asset = await _service.GetByCodeAsync(assetCode);
            if (asset == null)
                return NotFound();

            string viewName = asset.AssetType switch
            {
                "Book" => "BookDetails",
                "Hardware" => "HardwareDetails",
                "SoftwareLicense" => "SoftwareDetails",
                _ => null
            };

            if (viewName == null)
                return NotFound();

            return View(viewName, asset.Details);
        }


        [HttpGet]
        public async Task<IActionResult> Search(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("", "Please enter a name to search.");
                return View(new List<AssetViewModel>());
            }

            var results = await _service.SearchByNameAsync(name);

            return View("GetAllAssets", results);
        }
    }
}
