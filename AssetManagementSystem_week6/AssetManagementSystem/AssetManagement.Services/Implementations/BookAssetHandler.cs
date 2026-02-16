using AssetManagement.Data.UnitOfWork.Interfaces;
using AssetManagement.DTOs.Assets;
using AssetManagement.Models.Entities;
using AssetManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AssetManagement.Services.Implementations
{
    public class BookAssetHandler : IAssetTypeHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public int AssetTypeId => 1;

        public BookAssetHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateAsync(int assetId, object details)
        {
            var bookDto = new BookDetailsDto();

            if (details is JsonElement jsonElement)
            {
                bookDto = jsonElement.Deserialize<BookDetailsDto>(new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }

            var book = new Book
            {
                AssetId = assetId,
                Name = bookDto.Name,
                Author = bookDto.Author,
                PublishDate = bookDto.PublishDate
            };

            await _unitOfWork.Books.AddAsync(book);
        }

        public async Task UpdateAsync(int assetId, object details)
        {
            var bookDto = details is JsonElement jsonElement
        ? jsonElement.Deserialize<BookDetailsDto>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        : details as BookDetailsDto ?? throw new ArgumentException("Invalid details object");

            var book = await _unitOfWork.Books.GetAll()
                .FirstOrDefaultAsync(b => b.AssetId == assetId);

            if (book == null) throw new KeyNotFoundException("Book not found");

            book.Name = bookDto.Name;
            book.Author = bookDto.Author;
            book.PublishDate = bookDto.PublishDate;
        }

        public async Task<object> GetDetailsAsync(int assetId)
        {
            var book = await _unitOfWork.Books
                .GetAll()
                .FirstOrDefaultAsync(b => b.AssetId == assetId);

            if (book == null)
                throw new Exception("Book not found");

            return new BookDetailsDto
            {
                Name = book.Name,
                Author = book.Author,
                PublishDate = book.PublishDate
            };
        }

        public async Task<IEnumerable<int>> SearchAssetIdsByNameAsync(string name)
        {
            return await _unitOfWork.Books
                .GetAll()
                .Where(b => b.Name.Contains(name))
                .Select(b => b.AssetId)
                .ToListAsync();
        }


    }
}
