namespace TaxiBookingSystem.Data.Repositories.Interfaces
{
    public interface IDriverRepository : IGenericRepository<Driver>
    {
        Task<Driver?> GetByUserIdAsync(Guid userId);
        Task<List<Driver>> GetPendingApprovalAsync();
        Task<List<Driver>> GetAvailableDriversAsync();
        Task<List<Driver>> GetApprovedDriversAsync();
    }
}
