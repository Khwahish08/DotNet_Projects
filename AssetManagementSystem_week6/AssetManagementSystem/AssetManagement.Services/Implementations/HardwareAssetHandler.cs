using AssetManagement.Data.UnitOfWork.Interfaces;
using AssetManagement.DTOs.Hardwares;
using AssetManagement.Models.Entities;
using AssetManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AssetManagement.Services.Implementations
{
    public class HardwareAssetHandler : IAssetTypeHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public int AssetTypeId => 2;

        public HardwareAssetHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateAsync(int assetId, object details)
        {
            var hardwareDto = new HardwareDetailsDto();

            if (details is JsonElement jsonElement)
            {
                hardwareDto = jsonElement.Deserialize<HardwareDetailsDto>(new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }

            var hardware = new Hardware
            {
                AssetId = assetId,
                Name = hardwareDto.Name,
                Manufacturer = hardwareDto.Manufacturer,
                WarrantyYears = hardwareDto.WarrantyYears
            };

            await _unitOfWork.Hardwares.AddAsync(hardware);
        }

        public async Task UpdateAsync(int assetId, object details)
        {
            var hardwareDto = details is JsonElement jsonElement
        ? jsonElement.Deserialize<HardwareDetailsDto>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        : details as HardwareDetailsDto ?? throw new ArgumentException("Invalid details object");

            var hardware = await _unitOfWork.Hardwares.GetAll()
                .FirstOrDefaultAsync(b => b.AssetId == assetId);

            if (hardware == null) throw new KeyNotFoundException("Book not found");

            hardware.Name = hardwareDto.Name;
            hardware.Manufacturer = hardwareDto.Manufacturer;
            hardware.WarrantyYears = hardwareDto.WarrantyYears;
        }

        public async Task<object> GetDetailsAsync(int assetId)
        {
            var hardware = await _unitOfWork.Hardwares
                .GetAll()
                .FirstOrDefaultAsync(h => h.AssetId == assetId);

            if (hardware == null)
                throw new Exception("Hardware not found");

            return new HardwareDetailsDto
            {
                Name = hardware.Name,
                Manufacturer = hardware.Manufacturer,
                WarrantyYears = hardware.WarrantyYears
            };
        }
        public async Task<IEnumerable<int>> SearchAssetIdsByNameAsync(string name)
        {
            return await _unitOfWork.Hardwares
                .GetAll()
                .Where(b => b.Name.Contains(name))
                .Select(b => b.AssetId)
                .ToListAsync();
        }

    }


}
