using Intermediate.API.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Intermediate.API.DTOs;

public class ListingCreateDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    [Required]
    public decimal Price { get; set; }
    [Required]
    public ListingType Type { get; set; }
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

public class ListingReadDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int UserId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public List<ImageDto> Images { get; set; } = new();
}

public class ImageDto
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
}
