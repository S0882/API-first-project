using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Repository.DB;

public partial class Order
{
    [Key]
    public int Id { get; set; }
    [Required]
    public DateOnly OrderDate { get; set; }
    [Required]
    public decimal OrderSum { get; set; }
    [Required]
    public int UserId { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual User User { get; set; } = null!;
}
