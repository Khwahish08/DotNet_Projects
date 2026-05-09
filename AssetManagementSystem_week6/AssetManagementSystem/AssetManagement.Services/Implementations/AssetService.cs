using AssetManagement.Data.UnitOfWork.Interfaces;
using AssetManagement.DTOs.Assets;
using AssetManagement.Models.Entities;
using AssetManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace AssetManagement.Services.Implementations
{
    public class AssetService : IAssetService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEnumerable<IAssetTypeHandler> _handlers;
        private readonly ILogger<AssetService> _logger;
        public AssetService(
            IUnitOfWork unitOfWork,
            IEnumerable<IAssetTypeHandler> handlers,
            ILogger<AssetService> logger)
        {
            _unitOfWork = unitOfWork;
            _handlers = handlers;
            _logger = logger;
        }

        public async Task<string> AddAssetAsync(AssetDto dto)
        {
            _logger.LogInformation(
                "Starting asset creation for AssetTypeId: {AssetTypeId}",
                dto.AssetTypeId);

            var handler = _handlers
                .FirstOrDefault(h => h.AssetTypeId == dto.AssetTypeId);

            if (handler == null)
            {
                _logger.LogWarning(
                    "Invalid AssetTypeId provided: {AssetTypeId}",
                    dto.AssetTypeId);

                throw new Exception("Invalid Asset Type");
            }

            ValidateDetails(dto.Details);

            var asset = new Asset
            {
                AssetCode = await GenerateAssetCodeAsync(dto.AssetTypeId),
                AssetTypeId = dto.AssetTypeId
            };

            try
            {
                await _unitOfWork.Assets.AddAsync(asset);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogDebug(
                    "Base asset saved successfully. AssetId: {AssetId}, AssetCode: {AssetCode}",
                    asset.AssetId,
                    asset.AssetCode);

                await handler.CreateAsync(asset.AssetId, dto.Details);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation(
                    "Asset fully created successfully. AssetCode: {AssetCode}",
                    asset.AssetCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error occurred while creating asset of type {AssetTypeId}",
                    dto.AssetTypeId);

                throw new Exception("Save failed.");
            }

            return asset.AssetCode;
        }

        public async Task UpdateAssetAsync(UpdateAssetDto dto)
        {
            _logger.LogInformation(
                "Fetching asset with AssetCode {AssetCode}",
                dto.AssetCode);

            var asset = await _unitOfWork.Assets
                .GetAll()
                .FirstOrDefaultAsync(a => a.AssetCode == dto.AssetCode && !a.IsDeleted);

            if (asset == null)
            {
                _logger.LogWarning(
                    "Asset not found for AssetCode {AssetCode}",
                    dto.AssetCode);

                throw new Exception("Asset not found");
            }

            ValidateDetails(dto.Details);

            var handler = _handlers
                .FirstOrDefault(h => h.AssetTypeId == asset.AssetTypeId);

            if (handler == null)
            {
                _logger.LogError(
                    "Handler not found for AssetTypeId {AssetTypeId}",
                    asset.AssetTypeId);

                throw new Exception("Handler not found");
            }

            await handler.UpdateAsync(asset.AssetId, dto.Details);

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Asset with AssetId {AssetId} updated successfully",
                asset.AssetId);
        }

        public async Task<AssetResponseDto> GetByCodeAsync(string assetCode)
        {
            var asset = await _unitOfWork.Assets
                .GetAll()
                .Include(a => a.AssetType)
                .FirstOrDefaultAsync(a => a.AssetCode == assetCode && !a.IsDeleted);

            if (asset == null)
                throw new Exception("Asset not found");

            var handler = _handlers
                .FirstOrDefault(h => h.AssetTypeId == asset.AssetTypeId);

            if (handler == null)
                throw new Exception("Handler not found");

            var details = await handler.GetDetailsAsync(asset.AssetId);

            return new AssetResponseDto
            {
                AssetCode = asset.AssetCode,
                AssetType = asset.AssetType.AssetTypeName,
                Details = details
            };
        }

        public async Task<IEnumerable<AssetResponseDto>> GetAllAssetsAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all assets from database");

                var assets = await _unitOfWork.Assets
                    .GetAll()
                    .Include(a => a.AssetType)
                    .ToListAsync();

                _logger.LogInformation("Database returned {Count} asset records", assets.Count);

                var result = new List<AssetResponseDto>();

                foreach (var asset in assets)
                {
                    var handler = _handlers
                        .FirstOrDefault(h => h.AssetTypeId == asset.AssetTypeId);

                    if (handler == null)
                    {
                        _logger.LogWarning("No handler found for AssetTypeId {AssetTypeId}", asset.AssetTypeId);
                        continue;
                    }

                    var details = await handler.GetDetailsAsync(asset.AssetId);

                    result.Add(new AssetResponseDto
                    {
                        AssetCode = asset.AssetCode,
                        AssetType = asset.AssetType.AssetTypeName,
                        Details = details
                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all assets");
                throw; 
            }
        }

        public async Task<IEnumerable<AssetResponseDto>> GetAllAvailableAssetsAsync()
        {
            _logger.LogInformation("Fetching all available assets.");

            var assets = await _unitOfWork.Assets
                .GetAll()
                .Include(a => a.AssetType)
                .Where(a => !a.IsAssigned && !a.IsDeleted)
                .ToListAsync();

            _logger.LogDebug("Total unassigned assets fetched from DB: {Count}", assets.Count);

            var result = new List<AssetResponseDto>();

            foreach (var asset in assets)
            {
                var handler = _handlers
                    .FirstOrDefault(h => h.AssetTypeId == asset.AssetTypeId);

                if (handler == null)
                {
                    _logger.LogWarning("Handler not found for AssetTypeId: {AssetTypeId}",
                        asset.AssetTypeId);
                    continue;
                }

                var details = await handler.GetDetailsAsync(asset.AssetId);

                result.Add(new AssetResponseDto
                {
                    AssetCode = asset.AssetCode,
                    AssetType = asset.AssetType.AssetTypeName,
                    Details = details
                });
            }

            _logger.LogInformation("Available assets retrieval completed. Returned {Count} assets.",
                result.Count);

            return result;
        }

        public async Task DeleteAssetAsync(string assetCode)
        {
            _logger.LogInformation("Attempting to delete asset: {AssetCode}", assetCode);

            var asset = await _unitOfWork.Assets
                .GetAll()
                .FirstOrDefaultAsync(a => a.AssetCode == assetCode);

            if (asset == null)
            {
                _logger.LogWarning("Delete failed. Asset not found: {AssetCode}", assetCode);
                throw new Exception("Asset not found");
            }

            asset.IsDeleted = true;

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Asset soft deleted successfully: {AssetCode}", assetCode);
        }

        public async Task<IEnumerable<AssetResponseDto>> SearchByNameAsync(string name)
        {
            _logger.LogInformation("Starting search for assets with Name: {Name}", name);

            var assetIds = new List<int>();

            foreach (var handler in _handlers)
            {
                _logger.LogDebug("Searching in handler for AssetTypeId: {AssetTypeId}",
                    handler.AssetTypeId);

                var ids = await handler.SearchAssetIdsByNameAsync(name);
                assetIds.AddRange(ids);
            }

            if (!assetIds.Any())
            {
                _logger.LogInformation("No assets found for Name: {Name}", name);
                return Enumerable.Empty<AssetResponseDto>();
            }

            _logger.LogInformation("Found {Count} matching asset IDs", assetIds.Count);

            var assets = await _unitOfWork.Assets
                .GetAll()
                .Include(a => a.AssetType)
                .Where(a => assetIds.Contains(a.AssetId) && !a.IsDeleted)
                .ToListAsync();

            var result = new List<AssetResponseDto>();

            foreach (var asset in assets)
            {
                var handler = _handlers
                    .FirstOrDefault(h => h.AssetTypeId == asset.AssetTypeId);

                if (handler == null)
                {
                    _logger.LogWarning("Handler not found for AssetTypeId: {AssetTypeId}",
                        asset.AssetTypeId);
                    continue;
                }

                var details = await handler.GetDetailsAsync(asset.AssetId);

                result.Add(new AssetResponseDto
                {
                    AssetCode = asset.AssetCode,
                    AssetType = asset.AssetType.AssetTypeName,
                    Details = details
                });
            }

            _logger.LogInformation("Search completed. Returning {Count} assets", result.Count);

            return result;
        }

        private async Task<string> GenerateAssetCodeAsync(int assetTypeId)
        {
            string prefix = assetTypeId switch
            {
                1 => "B",
                2 => "H",
                3 => "S",
                _ => "X"
            };

            var lastAsset = await _unitOfWork.Assets
                .GetAll()
                .IgnoreQueryFilters() 
                .Where(a => a.AssetTypeId == assetTypeId)
                .OrderByDescending(a => a.AssetId) 
                .FirstOrDefaultAsync();

            int lastNumber = 0;

            if (lastAsset != null)
            {
                var codeNumberPart = lastAsset.AssetCode.Substring(1);
                if (!int.TryParse(codeNumberPart, out lastNumber))
                    lastNumber = 0;
            }

            return $"{prefix}{(lastNumber + 1):D4}";
        }

        private void ValidateDetails(object details)
        {
            var context = new ValidationContext(details);
            var results = new List<ValidationResult>();

            if (!Validator.TryValidateObject(details, context, results, true))
            {
                var errors = string.Join(", ", results.Select(r => r.ErrorMessage));
                throw new ValidationException(errors);
            }
        }

        
    }
}


