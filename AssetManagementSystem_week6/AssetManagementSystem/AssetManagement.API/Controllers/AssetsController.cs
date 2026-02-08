using AssetManagement.DTOs.Assets;
using AssetManagement.DTOs.Requests;
using AssetManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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
        [HttpPost]
        public async Task<IActionResult> AddAsset([FromBody] CreateAssetDto dto)
        {
            await _assetService.AddAssetAsync(dto);
            return Ok("Asset added successfully");
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllAssets()
        {
            var assets = await _assetService.GetAllAssetsAsync();
            return Ok(assets);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("assign")]
        public async Task<IActionResult> AssignAsset([FromBody] AssignAssetDto dto)
        {
            await _assetService.AssignAssetByCodeAsync(dto.AssetCode, dto.UserEmail);
            return Ok("Asset assigned successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("unassign")]
        public async Task<IActionResult> UnassignAsset([FromBody] UnassignAssetDto dto)
        {
            await _assetService.UnassignAssetAsync(dto.AssetCode);
            return Ok("Asset unassigned successfully");
        }

        [Authorize(Roles = "Employee")]
        [HttpPost("request")]
        public async Task<IActionResult> RequestAsset([FromBody] CreateAssetRequestDto dto)
        {
            await _assetService.RequestAssetAsync(dto.AssetCode, GetUserId());
            return Ok("Asset request submitted");
        }

        [Authorize(Roles = "Employee")]
        [HttpGet("my-assets")]
        public async Task<IActionResult> GetMyAssets()
        {
            return Ok(await _assetService.GetAssetsByUserAsync(GetUserId()));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("assigned")]
        public async Task<IActionResult> GetAssignedAssets()
        {
            var assets = await _assetService.GetAssignedAssetsForAdminAsync();
            return Ok(assets);
        }

        [AllowAnonymous]
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsset([FromQuery] string keyword)
        {
            var result = await _assetService.SearchAssetsAsync(keyword);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{assetCode}")]
        public async Task<IActionResult> DeleteAsset(string assetCode)
        {
            await _assetService.DeleteAssetAsync(assetCode);
            return Ok("Asset deleted successfully");
        }

        private int GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null)
                throw new UnauthorizedAccessException();
            return int.Parse(claim.Value);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("book/{assetCode}")]
        public async Task<IActionResult> UpdateBook(string assetCode, [FromBody] UpdateBookDto dto)
        {
            await _assetService.UpdateBookAsync(assetCode, dto);
            return Ok("Book updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("hardware/{assetCode}")]
        public async Task<IActionResult> UpdateHardware(string assetCode, [FromBody] UpdateHardwareDto dto)
        {
            await _assetService.UpdateHardwareAsync(assetCode, dto);
            return Ok("Hardware updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("software/{assetCode}")]
        public async Task<IActionResult> UpdateSoftware(string assetCode, [FromBody] UpdateSoftwareDto dto)
        {
            await _assetService.UpdateSoftwareAsync(assetCode, dto);
            return Ok("Software license updated successfully");
        }

        [AllowAnonymous]
        [HttpGet("{assetCode}")]
        public async Task<IActionResult> GetAssetByCode(string assetCode)
        {
            var assets = await _assetService.GetAllAssetsAsync();
            var asset = assets.FirstOrDefault(a => a.AssetCode == assetCode);

            if (asset == null)
                return NotFound();

            return Ok(asset);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("requests")]
        public async Task<IActionResult> GetPendingRequests()
        {
            var requests = await _assetService.GetPendingRequestsAsync();
            return Ok(requests);
        }


    }
}
