using Intermediate.API.Data;
using Intermediate.API.Models.Entities;
using Intermediate.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Intermediate.API.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(DataContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }
}

public class ListingRepository : GenericRepository<Listing>, IListingRepository
{
    public ListingRepository(DataContext context) : base(context) { }

    public async Task<IEnumerable<Listing>> GetWithImagesAsync()
    {
        return await _context.Listings
            .Include(l => l.Images)
            .Include(l => l.User)
            .ToListAsync();
    }

    public async Task<Listing?> GetWithImagesByIdAsync(int id)
    {
        return await _context.Listings
            .Include(l => l.Images)
            .Include(l => l.User)
            .FirstOrDefaultAsync(l => l.Id == id);
    }
}
