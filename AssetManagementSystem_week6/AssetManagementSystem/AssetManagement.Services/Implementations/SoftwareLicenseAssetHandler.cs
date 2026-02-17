using AssetManagement.Data.UnitOfWork.Interfaces;
using AssetManagement.DTOs.Softwares;
using AssetManagement.Models.Entities;
using AssetManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AssetManagement.Services.Implementations
{
    public class SoftwareLicenseAssetHandler : IAssetTypeHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public int AssetTypeId => 3;

        public SoftwareLicenseAssetHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateAsync(int assetId, object details)
        {
            var softwareDto = new SoftwareDetailsDto();

            if (details is JsonElement jsonElement)
            {
                softwareDto = jsonElement.Deserialize<SoftwareDetailsDto>(new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }

            var software = new SoftwareLicense
            {
                AssetId = assetId,
                Name = softwareDto.Name,
                LicenseKey = softwareDto.LicenseKey,
                ExpiryDate = softwareDto.ExpiryDate
            };

            await _unitOfWork.SoftwareLicenses.AddAsync(software);
        }

        public async Task UpdateAsync(int assetId, object details)
        {
            var softwareDto = details is JsonElement jsonElement
        ? jsonElement.Deserialize<SoftwareDetailsDto>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        : details as SoftwareDetailsDto ?? throw new ArgumentException("Invalid details object");

            var software = await _unitOfWork.SoftwareLicenses.GetAll()
                .FirstOrDefaultAsync(b => b.AssetId == assetId);

            if (software == null) throw new KeyNotFoundException("Software License not found");

            software.Name = softwareDto.Name;
            software.LicenseKey = softwareDto.LicenseKey;
            software.ExpiryDate = softwareDto.ExpiryDate;
        }

        public async Task<object> GetDetailsAsync(int assetId)
        {
            var software = await _unitOfWork.SoftwareLicenses
                .GetAll()
                .FirstOrDefaultAsync(s => s.AssetId == assetId);

            if (software == null)
                throw new Exception("Software License not found");

            return new SoftwareDetailsDto
            {
                Name = software.Name,
                LicenseKey = software.LicenseKey,
                ExpiryDate = software.ExpiryDate
            };
        }
        public async Task<IEnumerable<int>> SearchAssetIdsByNameAsync(string name)
        {
            return await _unitOfWork.SoftwareLicenses
                .GetAll()
                .Where(b => b.Name.Contains(name))
                .Select(b => b.AssetId)
                .ToListAsync();
        }

    }
}
