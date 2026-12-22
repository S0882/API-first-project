using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
        public record DtoProductPresentation(int Id, string ProductName, int Price, string? Description, string ImageUrl, DtoCategoryPresentation Category);
}