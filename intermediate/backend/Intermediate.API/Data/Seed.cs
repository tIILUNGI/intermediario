using Intermediate.API.Models.Entities;
using Intermediate.API.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Intermediate.API.Data;

public static class Seed
{
    public static async Task SeedData(DataContext context)
    {
        if (await context.Users.AnyAsync()) return;

        var users = new List<User>
        {
            new User { Name = "Admin", Email = "admin@intermediate.com", Phone = "900000000", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"), Type = UserType.Admin, IsVerified = true },
            new User { Name = "Vendedor Luanda", Email = "vendedor@test.com", Phone = "911111111", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"), Type = UserType.Seller, IsVerified = true },
            new User { Name = "Comprador Fiel", Email = "comprador@test.com", Phone = "922222222", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"), Type = UserType.Buyer }
        };

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();

        var seller = await context.Users.FirstAsync(u => u.Email == "vendedor@test.com");

        var listings = new List<Listing>
        {
            new Listing
            {
                Title = "Vivenda T3 no Talatona",
                Description = "Excelente vivenda em condomínio fechado com piscina.",
                Price = 150000000,
                Type = ListingType.House,
                Address = "Talatona, Luanda",
                Latitude = -8.9167,
                Longitude = 13.1833,
                UserId = seller.Id,
                Images = new List<Image> { new Image { Url = "https://images.unsplash.com/photo-1580587771525-78b9dba3b914?auto=format&fit=crop&w=800&q=80" } }
            },
            new Listing
            {
                Title = "Toyota Land Cruiser Prado 2022",
                Description = "Carro em estado novo, full extras, motor diesel.",
                Price = 45000000,
                Type = ListingType.Car,
                Address = "Maianga, Luanda",
                Latitude = -8.8333,
                Longitude = 13.2333,
                UserId = seller.Id,
                Images = new List<Image> { new Image { Url = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&w=800&q=80" } }
            }
        };

        await context.Listings.AddRangeAsync(listings);
        await context.SaveChangesAsync();
    }
}
