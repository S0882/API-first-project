using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

//The assignment asks the entity's namespace to be exactly the Entities project's namespace (Entities), with no extra segments
namespace Repository.DB;

public partial class Product
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string ProductName { get; set; } = null!;
    [Required]
    public int? CategoryId { get; set; }
    [Required]
    public int Price { get; set; }
    [Required]
    public string? Description { get; set; }
    [Required]
    public string ImageUrl { get; set; } = null!;

    public virtual Category? Category { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
