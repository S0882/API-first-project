using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public record DtoUserPresentation(int Id, string FirstName, string LastName, string Email);
    public record DtoUserForCreate([Required] string FirstName, [Required] string LastName, [EmailAddress, Required] string Email, [Required] string Password);
    public record DtoUserForUpdate([Required] string FirstName, [Required] string LastName, [EmailAddress, Required] string Email, [Required] string Password);
    public record DtoUserLogin([EmailAddress, Required] string Email, [Required] string Password);

}
