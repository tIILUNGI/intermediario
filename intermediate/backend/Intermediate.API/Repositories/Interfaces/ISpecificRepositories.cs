using Intermediate.API.Models.Entities;

namespace Intermediate.API.Repositories.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}

public interface IListingRepository : IGenericRepository<Listing>
{
    Task<IEnumerable<Listing>> GetWithImagesAsync();
    Task<Listing?> GetWithImagesByIdAsync(int id);
}
