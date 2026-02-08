using AssetManagementSystemWebAPI.DTOs;
using AssetManagementSystemWebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AssetManagementSystemWebAPI.Services.Interfaces;

namespace AssetManagementSystemWebAPI.Controllers
{
    [ApiController]
    [Route("api/assets")]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetService _assetService;

        public AssetsController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        [HttpPost]
        public async Task<IActionResult> AddAsset([FromBody] Asset asset)
        {
            await _assetService.AddAssetAsync(asset);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAssets()
        {
            var assets = await _assetService.GetAllAssetsAsync();
            return Ok(assets);
        }

        [HttpPut("assign")]
        public async Task<IActionResult> AssignAsset([FromBody] AssignAssetDto dto)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            await _assetService.AssignAssetByCodeAsync(dto.AssetCode, userId);

            return Ok("Asset assigned successfully");
        }

        [HttpPut("unassign")]
        public async Task<IActionResult> UnassignAsset([FromBody] UnassignAssetDto dto)
        {
            await _assetService.UnassignAssetAsync(dto.AssetCode);
            return Ok("Asset unassigned successfully");
        }

        [HttpPost("request")]
        public async Task<IActionResult> RequestAsset([FromBody] AssetRequestDto dto)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            await _assetService.RequestAssetAsync(dto.AssetCode, userId);
            return Ok("Asset request submitted");
        }

        [HttpGet("my-assets")]
        public async Task<IActionResult> GetMyAssets()
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var assets = await _assetService.GetAssetsByUserAsync(userId);
            return Ok(assets);
        }

        [HttpGet("assigned")]
        public async Task<IActionResult> GetAssignedAssets()
        {
            var assets = await _assetService.GetAllAssignedAssetsAsync();
            return Ok(assets);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchAsset([FromQuery] string keyword)
        {
            var result = await _assetService.SearchAssetsAsync(keyword);
            return Ok(result);
        }

        [HttpPut("{assetCode}")]
        public async Task<IActionResult> UpdateAsset(string assetCode, [FromBody] UpdateAssetDto dto)
        {
            if (assetCode != dto.AssetCode)
                return BadRequest("Asset code mismatch");

            await _assetService.UpdateAssetAsync(dto);
            return Ok("Asset updated successfully");
        }


        [HttpDelete("{assetCode}")]
        public async Task<IActionResult> DeleteAsset(string assetCode)
        {
            await _assetService.DeleteAssetAsync(assetCode);
            return Ok("Asset deleted successfully");
        }


    }

}
