using AssetManagement.DTOs.Assets;
using AssetManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.API.Controllers
{
    [ApiController]
    [Route("api/assets")]
    [Authorize]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetService _assetService;

        public AssetsController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("book")]
        public async Task<IActionResult> AddBook([FromBody] CreateBookDto dto)
        {
            await _assetService.AddBookAsync(dto);
            return Ok("Asset added successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("hardware")]
        public async Task<IActionResult> AddHardware(CreateHardwareDto dto)
        {
            await _assetService.AddHardwareAsync(dto);
            return Ok("Asset added successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("software")]
        public async Task<IActionResult> AddSoftware(CreateSoftwareDto dto)
        {
            await _assetService.AddSoftwareAsync(dto);
            return Ok("Asset added successfully");
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAssets()
        {
            var role = User.IsInRole("Admin") ? "Admin" : "Employee";
            var assets = await _assetService.GetAssetsForUserAsync(role);
            return Ok(assets);
        }

        [AllowAnonymous]
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsset([FromQuery] string keyword)
        {
            var result = await _assetService.SearchAssetsAsync(keyword);
            return Ok(result);
        }

        // Assign asset (Admin)
        [Authorize(Roles = "Admin")]
        [HttpPut("assign")]
        public async Task<IActionResult> AssignAsset([FromBody] AssignAssetDto dto)
        {
            await _assetService.AssignAssetByCodeAsync(dto.AssetCode, dto.UserId);
            return Ok("Asset assigned successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("unassign")]
        public async Task<IActionResult> UnassignAsset([FromBody] UnassignAssetDto dto)
        {
            await _assetService.UnassignAssetAsync(dto.AssetCode);
            return Ok("Asset unassigned successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("book/{assetCode}")]
        public async Task<IActionResult> UpdateBook(string assetCode, [FromBody] UpdateBookDto dto)
        {
            await _assetService.UpdateBookAsync(assetCode, dto);
            return Ok("Book updated successfully");
        }

        // Update Hardware (Admin)
        [Authorize(Roles = "Admin")]
        [HttpPut("hardware/{assetCode}")]
        public async Task<IActionResult> UpdateHardware(string assetCode, [FromBody] UpdateHardwareDto dto)
        {
            await _assetService.UpdateHardwareAsync(assetCode, dto);
            return Ok("Hardware updated successfully");
        }

        // Update Software (Admin)
        [Authorize(Roles = "Admin")]
        [HttpPut("software/{assetCode}")]
        public async Task<IActionResult> UpdateSoftware(string assetCode, [FromBody] UpdateSoftwareDto dto)
        {
            await _assetService.UpdateSoftwareAsync(assetCode, dto);
            return Ok("Software license updated successfully");
        }

        // Delete asset (Admin)
        [Authorize(Roles = "Admin")]
        [HttpDelete("{assetCode}")]
        public async Task<IActionResult> DeleteAsset(string assetCode)
        {
            await _assetService.DeleteAssetAsync(assetCode);
            return Ok("Asset deleted successfully");
        }

        // Get Book by AssetCode (Admin)
        [Authorize(Roles = "Admin")]
        [HttpGet("book/{assetCode}")]
        public async Task<IActionResult> GetBook(string assetCode)
        {
            var book = await _assetService.GetBookByCodeAsync(assetCode);

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        // Get Book by AssetCode (Admin)
        [Authorize(Roles = "Admin")]
        [HttpGet("hardware/{assetCode}")]
        public async Task<IActionResult> GetHardware(string assetCode)
        {
            var hardware = await _assetService.GetHardwareByCodeAsync(assetCode);

            if (hardware == null)
                return NotFound();

            return Ok(hardware);
        }

        // Get Book by AssetCode (Admin)
        [Authorize(Roles = "Admin")]
        [HttpGet("software/{assetCode}")]
        public async Task<IActionResult> GetSoftware(string assetCode)
        {
            var software = await _assetService.GetSoftwareByCodeAsync(assetCode);

            if (software == null)
                return NotFound();

            return Ok(software);
        }

        [AllowAnonymous] 
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableAssets()
        {
            var assets = await _assetService.GetAssetsForUserAsync("Employee"); 
            return Ok(assets);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("assigned")]
        public async Task<IActionResult> GetAssignedAssets()
        {
                var assignedAssets = await _assetService.GetAssignedAssetsForAdminAsync();
                return Ok(assignedAssets);
        }

    }
}
