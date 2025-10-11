using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RouteG04.BLL.DTOS
{
    public class UpdatedDepartmentdto
    {
        public int Id { get; set; }
        public DateTime? DatetOfCreation { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string Code { get; set; } = null!;

    }
}
