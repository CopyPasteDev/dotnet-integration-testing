using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebService.Domain.Requests;

public sealed record ProductRequest
{
    [Required]
    public required string Code { get; init; }

    [Required]
    public required string Description { get; init; }

    [JsonRequired]
    [Range(0.01, 1e10)]
    public decimal Price { get; init; }

    [JsonRequired]
    [Range(1, uint.MaxValue)]
    public uint StockQuantity { get; init; }
}
