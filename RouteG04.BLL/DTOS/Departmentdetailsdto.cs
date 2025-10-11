using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RouteG04.BLL.DTOS
{
  public class Departmentdetailsdto
    {
        public int DeptId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string Code { get; set; }
        public DateTime? DatetOfCreation { get; set; }

        public DateTime LastModificationon { get; set; }

        public int LastModificationby { get; set; }

      public bool IsDeleted { get; set; }

        public int createdby { get; set; }


    }
}
