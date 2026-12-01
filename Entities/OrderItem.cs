using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

//The assignment asks the entity's namespace to be exactly the Entities project's namespace (Entities), with no extra segments
namespace Repository.DB;

public partial class OrderItem
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int OrderId { get; set; }
    [Required]
    public int ProductId { get; set; }
    [Required]
    public int Quantity { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
