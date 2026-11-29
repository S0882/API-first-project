using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Repository.DB;

public partial class User
{
    [EmailAddress, Required]
    public string Email { get; set; } = null!;
    [Required]
    public string FirstName { get; set; } = null!;
    [Required]
    public string LastName { get; set; } = null!;
    [Required]
    public string Password { get; set; } = null!;
    [Key]
    public int Id { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
