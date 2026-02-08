using AssetManagementSystemWebAPI.Data;
using AssetManagementSystemWebAPI.DTOs;
using AssetManagementSystemWebAPI.Models;
using AssetManagementSystemWebAPI.Repositories.Implementations;
using AssetManagementSystemWebAPI.Repositories.Interfaces;
using AssetManagementSystemWebAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementSystemWebAPI.Services.Implementations
{
    public class AssetService : IAssetService
    {
        private readonly IAssetRepository _assetRepo;
        private readonly IAssetRequestRepository _requestRepo;

        public AssetService(IAssetRepository assetRepo, IAssetRequestRepository requestRepo)
        {
            _assetRepo = assetRepo;
            _requestRepo = requestRepo;
        }

        public async Task AddAssetAsync(Asset asset)
        {
            await _assetRepo.AddAsync(asset);
            await _assetRepo.SaveChangesAsync();
        }

        public async Task UpdateAssetAsync(UpdateAssetDto dto)
        {
            var asset = await _assetRepo.GetByCodeAsync(dto.AssetCode)
                ?? throw new Exception("Asset not found");

            asset.AssetType = dto.AssetType;
            asset.IsAssigned = dto.IsAssigned;

            await _assetRepo.SaveChangesAsync();
        }

        public async Task RequestAssetAsync(string assetCode, int userId)
        {
            var asset = await _assetRepo.GetByCodeAsync(assetCode);

            if (asset == null)
                throw new Exception("Asset not found");

            if (asset.IsAssigned)
                throw new Exception("Asset is already assigned");

            var existingRequest = await _requestRepo.GetPendingRequestAsync(asset.AssetId, userId);

            if (existingRequest != null)
                throw new Exception("You already have a pending request for this asset");

            var request = new AssetRequest
            {
                AssetId = asset.AssetId,
                UserId = userId,
                RequestedOn = DateTime.UtcNow,
                Status = Enums.RequestStatus.Pending
            };

            await _requestRepo.AddAsync(request);
            await _requestRepo.SaveChangesAsync();
        }


        public async Task AssignAssetAsync(int assetId, int userId)
        {
            var asset = await _assetRepo.GetByIdAsync(assetId)
                ?? throw new Exception("Asset not found");

            asset.IsAssigned = true;
            asset.AssignedToUserId = userId;

            await _assetRepo.SaveChangesAsync();
        }

        public async Task UnassignAssetAsync(string assetCode)
        {
            var asset = await _assetRepo.GetByCodeAsync(assetCode)
                ?? throw new Exception("Asset not found");

            if (!asset.IsAssigned)
                throw new Exception("Asset is not assigned");

            asset.IsAssigned = false;
            asset.AssignedToUserId = null;

            await _assetRepo.SaveChangesAsync();
        }

        public async Task<IEnumerable<Asset>> GetAssetsByUserAsync(int userId)
            => await _assetRepo.GetByUserIdAsync(userId);

        public async Task AssignAssetByCodeAsync(string assetCode, int userId)
        {
            var asset = await _assetRepo.GetByCodeAsync(assetCode);

            if (asset == null)
                throw new Exception("Asset not found");

            if (asset.IsAssigned)
                throw new Exception("Asset already assigned");

            asset.AssignedToUserId = userId;
            asset.IsAssigned = true;

            await _assetRepo.SaveChangesAsync();
        }

        public async Task<IEnumerable<Asset>> GetAllAssignedAssetsAsync()
            => await _assetRepo.GetAllAssignedAsync();

        public async Task<object> GetAllAssetsAsync()
        {
            var books = await _assetRepo.GetBooksAsync();
            var hardwares = await _assetRepo.GetHardwaresAsync();
            var software = await _assetRepo.GetSoftwareLicensesAsync();

            return new
            {
                AssetList = new object[]
                {
                new {
                    Books = books.Select(b => new {
                        SerialNumber = b.BookId,
                        b.Name,
                        b.Author,
                        DateOfPublish = b.PublishDate.ToString("dd-MM-yyyy"),
                        AssignedTo = b.Asset?.AssignedToUser?.FullName
                    })
                },
                new {
                    Hardware = hardwares.Select(h => new {
                        SerialNumber = h.HardwareId,
                        h.Name,
                        h.Manufacturer,
                        h.WarrantyYears,
                        AssignedTo = h.Asset?.AssignedToUser?.FullName
                    })
                },
                new {
                    SoftwareLicenses = software.Select(s => new {
                        SerialNumber = s.SoftwareLicenseId,
                        s.Name,
                        s.LicenseKey,
                        ExpiryDate = s.ExpiryDate.ToString("dd-MM-yyyy"),
                        AssignedTo = s.Asset?.AssignedToUser?.FullName
                    })
                }
                }
            };
        }

        public async Task<object> SearchAssetsAsync(string keyword)
        {
            keyword = keyword.ToLower();

            var books = (await _assetRepo.GetBooksAsync())
                .Where(b =>
                    b.Name.ToLower().Contains(keyword) ||
                    b.Author.ToLower().Contains(keyword) ||
                    b.Asset.AssetCode.ToLower().Contains(keyword))
                .Select(b => new
                {
                    AssetType = "Book",
                    b.BookId,
                    b.Name,
                    b.Author,
                    AssignedTo = b.Asset?.AssignedToUser?.FullName
                });

            var hardware = (await _assetRepo.GetHardwaresAsync())
                .Where(h =>
                    h.Name.ToLower().Contains(keyword) ||
                    h.Manufacturer.ToLower().Contains(keyword) ||
                    h.Asset.AssetCode.ToLower().Contains(keyword))
                .Select(h => new
                {
                    AssetType = "Hardware",
                    h.HardwareId,
                    h.Name,
                    h.Manufacturer,
                    AssignedTo = h.Asset?.AssignedToUser?.FullName
                });

            var software = (await _assetRepo.GetSoftwareLicensesAsync())
                .Where(s =>
                    s.Name.ToLower().Contains(keyword) ||
                    s.LicenseKey.ToLower().Contains(keyword) ||
                    s.Asset.AssetCode.ToLower().Contains(keyword))
                .Select(s => new
                {
                    AssetType = "Software",
                    s.SoftwareLicenseId,
                    s.Name,
                    s.LicenseKey,
                    AssignedTo = s.Asset?.AssignedToUser?.FullName
                });

            return new
            {
                Books = books,
                Hardware = hardware,
                SoftwareLicenses = software
            };
        }


        public async Task DeleteAssetAsync(string assetCode)
        {
            var asset = await _assetRepo.GetByCodeAsync(assetCode);

            if (asset == null)
                throw new Exception("Asset not found");

            await _assetRepo.DeleteAsync(asset);
            await _assetRepo.SaveChangesAsync();
        }

    }

}
