using AssetManagement.Data.UnitOfWork.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public UsersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _unitOfWork.Users
                .GetAll()
                .Include(u => u.UserRole)
                .Select(u => new
                {
                    u.UserId,
                    u.FullName,
                    u.Email,
                    Role = u.UserRole.RoleName
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            _unitOfWork.Users.Remove(user);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}
