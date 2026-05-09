using AssetManagement.Data.Context;
using AssetManagement.Data.Repositories.Implementations;
using AssetManagement.Data.Repositories.Interfaces;
using AssetManagement.Data.UnitOfWork.Interfaces;
using AssetManagement.Models.Entities;

namespace AssetManagement.Data.UnitOfWork.Implementations
{
        public class UnitOfWork : IUnitOfWork
        {
            private readonly AppDbContext _context;

            public IRepository<Asset> Assets { get; }
            public IRepository<Book> Books { get; }
            public IRepository<Hardware> Hardwares { get; }
            public IRepository<SoftwareLicense> SoftwareLicenses { get; }
            public IRepository<User> Users { get; }
            public IRepository<AssetRequest> AssetRequests { get; }
            public IRepository<UserRole> UserRoles { get; }
            public IRepository<AssetType> AssetTypes { get; }

        public UnitOfWork(AppDbContext context)
        {
                _context = context;
                Assets = new Repository<Asset>(_context);
                Books = new Repository<Book>(_context);
                Hardwares = new Repository<Hardware>(_context);
                SoftwareLicenses = new Repository<SoftwareLicense>(_context);
                Users = new Repository<User>(_context);
                AssetRequests = new Repository<AssetRequest>(_context);
                UserRoles = new Repository<UserRole>(_context);
            AssetTypes = new Repository<AssetType>(_context);
        }

            public async Task<int> SaveChangesAsync()
            {
                return await _context.SaveChangesAsync();
            }
        }

}
