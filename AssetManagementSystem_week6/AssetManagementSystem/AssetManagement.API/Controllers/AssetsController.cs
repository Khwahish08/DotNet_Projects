using AssetManagement.DTOs.Assets;
using AssetManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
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
        private readonly ILogger<AssetsController> _logger;

        public AssetsController(IAssetService assetService, ILogger<AssetsController> logger)
        {
            _assetService = assetService;
            _logger = logger;
        }

        [Authorize(Roles ="Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllAssets()
        {
            _logger.LogInformation("Admin requested all assets");

            var assets = await _assetService.GetAllAssetsAsync();

            _logger.LogInformation("Returned {AssetCount} assets", assets.Count());

            return Ok(assets);
        }

        [HttpGet("{assetCode}")]
        public async Task<IActionResult> GetAsset(string assetCode)
        {
            try
            {
                _logger.LogInformation("Fetching asset {AssetCode}", assetCode);
                var result = await _assetService.GetByCodeAsync(assetCode);
                _logger.LogInformation("Asset {AssetCode} fetched successfully", assetCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching asset {AssetCode}", assetCode);
                return NotFound(ex.Message);
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                _logger.LogWarning("Search attempted with empty name.");
                return BadRequest("Name is required");
            }

            _logger.LogInformation("Search request received for Name: {Name}", name);

            var result = await _assetService.SearchByNameAsync(name);

            _logger.LogInformation("Search completed for Name: {Name}. Result count: {Count}",
                name, result.Count());

            return Ok(result);
        }


        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableAsset()
        {
            _logger.LogInformation("GetAvailableAsset endpoint called.");

            var assets = await _assetService.GetAllAvailableAssetsAsync();

            _logger.LogInformation("GetAvailableAsset completed. Returned {Count} assets.",
                assets.Count());

            return Ok(assets);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<string>> CreateAsset([FromBody] AssetDto dto)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            _logger.LogInformation(
                "User {Email} attempting to create asset of type {AssetTypeId}",
                email,
                dto.AssetTypeId);

            try
            {
                var assetCode = await _assetService.AddAssetAsync(dto);

                _logger.LogInformation(
                    "Asset created successfully. AssetCode: {AssetCode}, CreatedBy: {Email}",
                    assetCode,
                    email);

                return CreatedAtAction(
                    nameof(GetAsset),
                    new { assetCode },
                    assetCode
                );
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Asset creation failed for AssetTypeId: {AssetTypeId} by {Email}",
                    dto.AssetTypeId,
                    email);

                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsset([FromBody] UpdateAssetDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "UnknownUser";

            _logger.LogInformation(
                "User {Email} attempting to update asset {AssetCode}",
                email,
                dto.AssetCode);

            try
            {
                await _assetService.UpdateAssetAsync(dto);

                _logger.LogInformation("Asset {AssetCode} updated successfully by {Email}",
                    dto.AssetCode,
                    email);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Asset update failed for {AssetCode} by {Email}",
                    dto.AssetCode,
                    email);

                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{assetCode}")]
        public async Task<IActionResult> Delete(string assetCode)
        {
            _logger.LogInformation("Delete request received for AssetCode: {AssetCode}", assetCode);

            try
            {
                await _assetService.DeleteAssetAsync(assetCode);

                _logger.LogInformation("Asset deleted successfully: {AssetCode}", assetCode);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Delete failed. Asset not found: {AssetCode}",
                    assetCode);

                return NotFound(ex.Message);
            }
        }
    }
}
