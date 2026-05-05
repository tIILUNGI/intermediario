namespace Intermediate.API.Models.Entities;

public class Image
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string PublicId { get; set; } = string.Empty;

    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;
}
