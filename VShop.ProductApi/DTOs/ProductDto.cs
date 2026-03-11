using System.ComponentModel.DataAnnotations;
using VShop.ProductApi.Models;

namespace VShop.ProductApi.DTOs;

public class ProductDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "The Name is required.")]
    [MinLength(3)]
    [MaxLength(100)]
    public string? Name { get; set; }

    [Required(ErrorMessage = "The Price is required.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "The Description is required.")]
    [MinLength(5)]
    [MaxLength(200)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "The Description is required.")]
    [MinLength(5)]
    [MaxLength(200)]
    public long Stock { get; set; }
    public string? ImageUrl { get; set; }

    public Category? Category { get; set; }
    public int CategoryId { get; set; }
}
