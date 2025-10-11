using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RouteG04.BLL.DTOS
{
  public class CreatedDepartmentdto
    {
   
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string Code { get; set; } = null!;

        public DateTime? DatetOfCreation { get; set; }


    }
}
