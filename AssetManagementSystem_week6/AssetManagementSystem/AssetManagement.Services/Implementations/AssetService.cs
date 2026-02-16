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
            var handler = _handlers
                .FirstOrDefault(h => h.AssetTypeId == dto.AssetTypeId);

            if (handler == null)
                throw new Exception("Invalid Asset Type");

            ValidateDetails(dto.Details);

            var asset = new Asset
            {
                AssetCode = await GenerateAssetCodeAsync(dto.AssetTypeId),
                AssetTypeId = dto.AssetTypeId
            };

            //try
            //{
            //    await _unitOfWork.Assets.AddAsync(asset);
            //    await _unitOfWork.SaveChangesAsync();
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception("First save failed: " + ex.InnerException?.Message);
            //}

            try
            {
                await _unitOfWork.Assets.AddAsync(asset);
                await _unitOfWork.SaveChangesAsync();
                await handler.CreateAsync(asset.AssetId, dto.Details);
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Save failed: " + ex.InnerException?.Message);
            }

            return asset.AssetCode;
        }


        public async Task UpdateAssetAsync(UpdateAssetDto dto)
        {
            var asset = await _unitOfWork.Assets
                .GetAll()
                .FirstOrDefaultAsync(a => a.AssetCode == dto.AssetCode && !a.IsDeleted);

            if (asset == null)
                throw new Exception("Asset not found");

            ValidateDetails(dto.Details);

            var handler = _handlers
                .FirstOrDefault(h => h.AssetTypeId == asset.AssetTypeId);

            if (handler == null)
                throw new Exception("Handler not found");

            await handler.UpdateAsync(asset.AssetId, dto.Details);

            await _unitOfWork.SaveChangesAsync();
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
            var assets = await _unitOfWork.Assets
                .GetAll()
                .Include(a => a.AssetType)
                .ToListAsync();

            var result = new List<AssetResponseDto>();

            foreach (var asset in assets)
            {
                var handler = _handlers.FirstOrDefault(h => h.AssetTypeId == asset.AssetTypeId);

                if (handler == null)
                    continue;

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

        public async Task<IEnumerable<AssetResponseDto>> GetAllAvailableAssetsAsync()
        {
            var assets = await _unitOfWork.Assets
                .GetAll()
                .Include(a => a.AssetType)
                .ToListAsync();

            var result = new List<AssetResponseDto>();

            foreach (var asset in assets)
            {
                var handler = _handlers.FirstOrDefault(h => h.AssetTypeId == asset.AssetTypeId && !asset.IsAssigned);

                if (handler == null)
                    continue;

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

        public async Task DeleteAssetAsync(string assetCode)
        {
            var asset = await _unitOfWork.Assets
                .GetAll()
                .FirstOrDefaultAsync(a => a.AssetCode == assetCode);

            if (asset == null)
                throw new Exception("Asset not found");

            asset.IsDeleted = true;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<AssetResponseDto>> SearchByNameAsync(string name)
        {
            var assetIds = new List<int>();

            foreach (var handler in _handlers)
            {
                var ids = await handler.SearchAssetIdsByNameAsync(name);
                assetIds.AddRange(ids);
            }

            if (!assetIds.Any())
                return Enumerable.Empty<AssetResponseDto>();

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
                    continue;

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


