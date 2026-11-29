using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Repository.DB;

public partial class Category
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string CategoryName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
