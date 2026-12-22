using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public record DtoOrderPresentation(int Id, DtoUserPresentation User, DateOnly OrderDate, decimal OrderSum, List<DtoOrderItemPresentation> OrderItems);
    public record DtoOrderForCreate(int UserId, DateOnly OrderDate, List<DtoOrderItemForOrder> OrderItems);
}
