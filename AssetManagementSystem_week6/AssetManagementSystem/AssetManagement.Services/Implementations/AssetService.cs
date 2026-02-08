using AssetManagement.Data.Repositories.Implementations;
using AssetManagement.Data.Repositories.Interfaces;
using AssetManagement.DTOs.Assets;
using AssetManagement.DTOs.Requests;
using AssetManagement.Models.Entities;
using AssetManagement.Models.Enums;
using AssetManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.Services.Implementations
{
    public class AssetService : IAssetService
    {
        private readonly IAssetRepository _assetRepo;
        private readonly IAssetRequestRepository _requestRepo;
        private readonly IUserRepository _userRepository;

        public AssetService(IAssetRepository assetRepo, IAssetRequestRepository requestRepo, IUserRepository userRepository)
        {
            _assetRepo = assetRepo;
            _requestRepo = requestRepo;
            _userRepository = userRepository;
        }

        public async Task AddAssetAsync(CreateAssetDto dto)
        {
            var assetCode = await GenerateAssetCodeAsync(dto.AssetType);

            var asset = new Asset
            {
                AssetCode = assetCode,
                AssetType = dto.AssetType,
                IsAssigned = false
            };

            await _assetRepo.AddAsync(asset);
            await _assetRepo.SaveChangesAsync();

            switch (dto.AssetType)
            {
                case AssetType.Book:
                    var book = new Book
                    {
                        Name = dto.Name,
                        Author = dto.Author!,
                        PublishDate = dto.PublishDate!.Value,
                        AssetId = asset.AssetId
                    };
                    await _assetRepo.AddBookAsync(book);
                    break;

                case AssetType.Hardware:
                    var hardware = new Hardware
                    {
                        Name = dto.Name,
                        Manufacturer = dto.Manufacturer!,
                        WarrantyYears = dto.WarrantyYears!.Value,
                        AssetId = asset.AssetId
                    };
                    await _assetRepo.AddHardwareAsync(hardware);
                    break;

                case AssetType.SoftwareLicense:
                    var software = new SoftwareLicense
                    {
                        Name = dto.Name,
                        LicenseKey = dto.LicenseKey!,
                        ExpiryDate = dto.ExpiryDate!.Value,
                        AssetId = asset.AssetId
                    };
                    await _assetRepo.AddSoftwareAsync(software);
                    break;
            }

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
                Status = RequestStatus.Pending
            };

            await _requestRepo.AddAsync(request);
            await _requestRepo.SaveChangesAsync();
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

        public async Task<IEnumerable<Asset>> GetAllAssignedAssetsAsync()
            => await _assetRepo.GetAllAssignedAsync();

        public async Task<List<AssetResponseDto>> GetAllAssetsAsync()
        {
            var assets = await _assetRepo.GetAllAssetsWithDetailsAsync();

            return assets.Select(a => new AssetResponseDto
            {
                AssetCode = a.AssetCode,
                AssetType = a.AssetType,
                IsAssigned = a.IsAssigned,

                Name = a.AssetType switch
                {
                    AssetType.Book => a.Book!.Name,
                    AssetType.Hardware => a.Hardware!.Name,
                    AssetType.SoftwareLicense => a.SoftwareLicense!.Name,
                    _ => string.Empty
                },

                Author = a.Book?.Author,
                PublishDate = a.Book?.PublishDate,

                Manufacturer = a.Hardware?.Manufacturer,
                WarrantyYears = a.Hardware?.WarrantyYears,

                LicenseKey = a.SoftwareLicense?.LicenseKey,
                ExpiryDate = a.SoftwareLicense?.ExpiryDate
            }).ToList();
        }

        public async Task<AssetSearchResultDto> SearchAssetsAsync(string keyword)
        {
            keyword = keyword.ToLower();

            var books = (await _assetRepo.GetBooksAsync())
                .Where(b =>
                    b.Name.ToLower().Contains(keyword) ||
                    b.Author.ToLower().Contains(keyword) ||
                    b.Asset.AssetCode.ToLower().Contains(keyword))
                .Select(b => new AssetSearchItemDto
                {
                    AssetType = "Book",
                    AssetCode = b.Asset.AssetCode,
                    Name = b.Name,
                    ExtraInfo = b.Author,
                    AssignedTo = b.Asset.AssignedToUser?.FullName
                })
                .ToList();

            var hardware = (await _assetRepo.GetHardwaresAsync())
                .Where(h =>
                    h.Name.ToLower().Contains(keyword) ||
                    h.Manufacturer.ToLower().Contains(keyword) ||
                    h.Asset.AssetCode.ToLower().Contains(keyword))
                .Select(h => new AssetSearchItemDto
                {
                    AssetType = "Hardware",
                    AssetCode = h.Asset.AssetCode,
                    Name = h.Name,
                    ExtraInfo = h.Manufacturer,
                    AssignedTo = h.Asset.AssignedToUser?.FullName
                })
                .ToList();

            var software = (await _assetRepo.GetSoftwareLicensesAsync())
                .Where(s =>
                    s.Name.ToLower().Contains(keyword) ||
                    s.LicenseKey.ToLower().Contains(keyword) ||
                    s.Asset.AssetCode.ToLower().Contains(keyword))
                .Select(s => new AssetSearchItemDto
                {
                    AssetType = "Software",
                    AssetCode = s.Asset.AssetCode,
                    Name = s.Name,
                    ExtraInfo = s.LicenseKey,
                    AssignedTo = s.Asset.AssignedToUser?.FullName
                })
                .ToList();

            return new AssetSearchResultDto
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

        private async Task<string> GenerateAssetCodeAsync(AssetType type)
        {
            string prefix = type switch
            {
                AssetType.Book => "B",
                AssetType.Hardware => "H",
                AssetType.SoftwareLicense => "S",
                _ => throw new ArgumentOutOfRangeException()
            };

            var lastCode = await _assetRepo.GetLastAssetCodeAsync(type);

            int nextNumber = 1;

            if (!string.IsNullOrEmpty(lastCode))
            {
                nextNumber = int.Parse(lastCode.Substring(1)) + 1;
            }

            return $"{prefix}{nextNumber:D4}";
        }

        public async Task UpdateBookAsync(string assetCode, UpdateBookDto dto)
        {
            var asset = await _assetRepo.GetBookAssetByCodeAsync(assetCode)
                ?? throw new Exception("Book not found");

            asset.Book!.Name = dto.Name;
            asset.Book.Author = dto.Author;
            asset.Book.PublishDate = dto.PublishDate;

            await _assetRepo.SaveChangesAsync();
        }


        public async Task UpdateHardwareAsync(string assetCode, UpdateHardwareDto dto)
        {
            var asset = await _assetRepo.GetHardwareAssetByCodeAsync(assetCode)
                ?? throw new Exception("Hardware not found");

            asset.Hardware!.Name = dto.Name;
            asset.Hardware.Manufacturer = dto.Manufacturer;
            asset.Hardware.WarrantyYears = dto.WarrantyYears;

            await _assetRepo.SaveChangesAsync();
        }

        public async Task UpdateSoftwareAsync(string assetCode, UpdateSoftwareDto dto)
        {
            var asset = await _assetRepo.GetSoftwareAssetByCodeAsync(assetCode)
                ?? throw new Exception("Software not found");

            asset.SoftwareLicense!.Name = dto.Name;
            asset.SoftwareLicense.LicenseKey = dto.LicenseKey;
            asset.SoftwareLicense.ExpiryDate = dto.ExpiryDate;

            await _assetRepo.SaveChangesAsync();
        }

        public async Task AssignAssetByCodeAsync(string assetCode, string userEmail)
        {
            var asset = await _assetRepo.GetByCodeAsync(assetCode)
                ?? throw new Exception("Asset not found");

            if (asset.IsAssigned)
                throw new Exception("Asset already assigned");

            var user = await _userRepository.GetByEmailAsync(userEmail)
                ?? throw new Exception("User not found");

            asset.AssignedToUserId = user.UserId;
            asset.IsAssigned = true;

            await _assetRepo.SaveChangesAsync();
        }

        public async Task<List<AssignedAssetDto>> GetAssignedAssetsForAdminAsync()
        {
            var assets = await _assetRepo.GetAllAssignedAsync();

            return assets.Select(a => new AssignedAssetDto
            {
                AssetCode = a.AssetCode,

                Name = a.AssetType switch
                {
                    AssetType.Book => a.Book!.Name,
                    AssetType.Hardware => a.Hardware!.Name,
                    AssetType.SoftwareLicense => a.SoftwareLicense!.Name,
                    _ => string.Empty
                },

                AssignedToEmail = a.AssignedToUser!.Email
            }).ToList();
        }

        public async Task<List<AssetRequestDto>> GetPendingRequestsAsync()
        {
            var requests = await _requestRepo.GetPendingRequestsAsync();

            return requests.Select(r => new AssetRequestDto
            {
                AssetCode = r.Asset.AssetCode,

                AssetName = r.Asset.AssetType switch
                {
                    AssetType.Book => r.Asset.Book!.Name,
                    AssetType.Hardware => r.Asset.Hardware!.Name,
                    AssetType.SoftwareLicense => r.Asset.SoftwareLicense!.Name,
                    _ => string.Empty
                },

                UserEmail = r.User.Email
            }).ToList();
        }

    }
}
