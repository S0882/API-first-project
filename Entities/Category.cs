using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

//The assignment asks the entity classes to be in the Entities project
//The assignment asks the entity's namespace to be exactly the Entities project's namespace (Entities), with no extra segments
namespace Repository.DB;

public partial class Category
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string CategoryName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
