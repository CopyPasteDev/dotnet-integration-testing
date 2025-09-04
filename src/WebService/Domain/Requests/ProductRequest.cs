using System.ComponentModel.DataAnnotations;

namespace WebService.Domain.Requests;

public record ProductRequest(
    [Required] string Code,
    [Required] string Description,
    [Required] [Range(0.01, 1e10)] decimal Price,
    [Range(1, uint.MaxValue)] uint StockQuantity
);