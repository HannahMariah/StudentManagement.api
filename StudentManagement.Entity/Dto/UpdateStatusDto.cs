using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Entity.Dto
{
    public class UpdateStatusDto
    {
        public int ApplicationId { get; set; }
        public string NewStatus { get; set; }  
    }
}
