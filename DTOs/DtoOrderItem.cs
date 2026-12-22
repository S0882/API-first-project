using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
        public record DtoOrderItemForOrder(int ProductId, int Quantity);
        public record DtoOrderItemPresentation(int Id, DtoProductPresentation Product, int Quantity);
}