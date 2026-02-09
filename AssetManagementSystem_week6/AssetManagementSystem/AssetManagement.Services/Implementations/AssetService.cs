using AssetManagement.Data.Repositories.Implementations;
using AssetManagement.Data.Repositories.Interfaces;
using AssetManagement.DTOs.Assets;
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

        public async Task AddBookAsync(CreateBookDto dto)
        {
            var assetCode = await GenerateAssetCodeAsync(AssetType.Book);

            var asset = new Asset
            {
                AssetCode = assetCode,
                AssetType = AssetType.Book,
                IsAssigned = false
            };

            await _assetRepo.AddAsync(asset);
            await _assetRepo.SaveChangesAsync(); 

            var book = new Book
            {
                Name = dto.Name,
                Author = dto.Author,
                PublishDate = dto.PublishDate,
                AssetId = asset.AssetId
            };

            await _assetRepo.AddBookAsync(book);
            await _assetRepo.SaveChangesAsync();
        }

        public async Task AddHardwareAsync(CreateHardwareDto dto)
        {
            var assetCode = await GenerateAssetCodeAsync(AssetType.Hardware);

            var asset = new Asset
            {
                AssetCode = assetCode,
                AssetType = AssetType.Hardware,
                IsAssigned = false
            };

            await _assetRepo.AddAsync(asset);
            await _assetRepo.SaveChangesAsync(); 

            var hardware = new Hardware
            {
                Name = dto.Name,
                Manufacturer = dto.Manufacturer,
                WarrantyYears = dto.WarrantyYears,
                AssetId = asset.AssetId
            };

            await _assetRepo.AddHardwareAsync(hardware);
            await _assetRepo.SaveChangesAsync();
        }

        public async Task AddSoftwareAsync(CreateSoftwareDto dto)
        {
            var assetCode = await GenerateAssetCodeAsync(AssetType.SoftwareLicense);

            var asset = new Asset
            {
                AssetCode = assetCode,
                AssetType = AssetType.SoftwareLicense,
                IsAssigned = false
            };

            await _assetRepo.AddAsync(asset);
            await _assetRepo.SaveChangesAsync(); 

            var software = new SoftwareLicense
            {
                Name = dto.Name,
                LicenseKey = dto.LicenseKey,
                ExpiryDate = dto.ExpiryDate,
                AssetId = asset.AssetId
            };

            await _assetRepo.AddSoftwareAsync(software);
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

        public async Task<IEnumerable<AssetDto>> GetAssetsByUserAsync(int userId)
        {
            var assets = await _assetRepo.GetByUserIdAsync(userId);

            return assets.Select(a => new AssetDto
            {
                AssetCode = a.AssetCode,
                AssetType = a.AssetType.ToString(),
                IsAssigned = a.IsAssigned,
                AssignedToUserName = a.AssignedToUser?.FullName,
                Name = a.AssetType switch
                {
                    AssetType.Book => a.Book?.Name,
                    AssetType.Hardware => a.Hardware?.Name,
                    AssetType.SoftwareLicense => a.SoftwareLicense?.Name,
                    _ => null
                }
            });
        }

        public async Task<IEnumerable<Asset>> GetAllAssignedAssetsAsync()
            => await _assetRepo.GetAllAssignedAsync();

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

        public async Task AssignAssetByCodeAsync(string assetCode, int userId)
        {
            var asset = await _assetRepo.GetByCodeAsync(assetCode)
                ?? throw new Exception("Asset not found");

            if (asset.IsAssigned)
                throw new Exception("Asset already assigned");

            asset.AssignedToUserId = userId;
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
                    AssetType.Book => a.Book?.Name ?? "(No Name)",
                    AssetType.Hardware => a.Hardware?.Name ?? "(No Name)",
                    AssetType.SoftwareLicense => a.SoftwareLicense?.Name ?? "(No Name)",
                    _ => "(Unknown)"
                },

                AssignedToEmail = a.AssignedToUser?.Email ?? "(Unassigned)"
            }).ToList();
        }


        public async Task<List<AssetResponseDto>> GetAssetsForUserAsync(string role)
        {
            var assets = role == "Admin"
                ? await _assetRepo.GetAllAssetsWithDetailsAsync()
                : await _assetRepo.GetAllUnassignedAssetsAsync(); 

            return assets.Select(a => new AssetResponseDto
            {
                AssetCode = a.AssetCode,
                AssetType = a.AssetType,
                IsAssigned = role == "Admin" ? a.IsAssigned : false, 
                Name = a.AssetType switch
                {
                    AssetType.Book => a.Book!.Name,
                    AssetType.Hardware => a.Hardware!.Name,
                    AssetType.SoftwareLicense => a.SoftwareLicense!.Name,
                    _ => string.Empty
                },
                AssignedToEmail = role == "Admin" ? a.AssignedToUser?.Email : null
            }).ToList();
        }

        public async Task<UpdateBookDto?> GetBookByCodeAsync(string assetCode)
        {
            var book = await _assetRepo.GetBookByCodeAsync(assetCode);

            if (book == null)
                return null;

            return new UpdateBookDto
            {
                Name = book.Name,
                Author = book.Author,
                PublishDate = book.PublishDate
            };
        }

        public async Task<UpdateHardwareDto?> GetHardwareByCodeAsync(string assetCode)
        {
            var hardware = await _assetRepo.GetHardwareByCodeAsync(assetCode);

            if (hardware == null)
                return null;

            return new UpdateHardwareDto
            {
                Name = hardware.Name,
                Manufacturer = hardware.Manufacturer,
                WarrantyYears = hardware.WarrantyYears
            };
        }

        public async Task<UpdateSoftwareDto?> GetSoftwareByCodeAsync(string assetCode)
        {
            var software = await _assetRepo.GetSoftwareByCodeAsync(assetCode);

            if (software == null)
                return null;

            return new UpdateSoftwareDto
            {
                Name = software.Name,
                LicenseKey = software.LicenseKey,
                ExpiryDate = software.ExpiryDate
            };
        }
    }
}

