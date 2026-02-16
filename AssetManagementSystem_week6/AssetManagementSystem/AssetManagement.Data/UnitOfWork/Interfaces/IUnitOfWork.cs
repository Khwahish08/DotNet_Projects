using AssetManagement.Data.Repositories.Interfaces;
using AssetManagement.Models.Entities;

namespace AssetManagement.Data.UnitOfWork.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Asset> Assets { get; }
        IRepository<Book> Books { get; }
        IRepository<Hardware> Hardwares { get; }
        IRepository<SoftwareLicense> SoftwareLicenses { get; }
        IRepository<User> Users { get; }
        IRepository<AssetRequest> AssetRequests { get; }
        IRepository<UserRole> UserRoles { get; }
        IRepository<AssetType> AssetTypes { get; }

        Task<int> SaveChangesAsync();
    }

}
