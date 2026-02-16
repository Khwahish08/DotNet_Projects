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
            var assets = await _assetService.GetAllAssetsAsync();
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
                return BadRequest("Name is required");

            var result = await _assetService.SearchByNameAsync(name);
            return Ok(result);
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableAsset()
        {
            var assets = await _assetService.GetAllAvailableAssetsAsync();
            return Ok(assets);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<string>> CreateAsset([FromBody] AssetDto dto)
        {
            int id = dto.AssetTypeId;
            var data = dto.Details;

            try
            {
                var assetCode = await _assetService.AddAssetAsync(dto);

                return CreatedAtAction(
                    nameof(GetAsset),
                    new { assetCode },
                    assetCode
                    );

            }
            catch (Exception exception)
            {
                return BadRequest(exception.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> UpdateAsset([FromBody] UpdateAssetDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _assetService.UpdateAssetAsync(dto);
                return NoContent();  
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);  
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{assetCode}")]
        public async Task<IActionResult> Delete(string assetCode)
        {
            try
            {
                await _assetService.DeleteAssetAsync(assetCode);
                return NoContent();
            }
            catch (Exception exception)
            {
                return NotFound(exception.Message);
            }
        }
    }
}
