using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Entity.Dto
{
    public class ApplicationFilterDto
    {
        public string? StudentName { get; set; }
        public string? Status { get; set; }
        public int? CourseId { get; set; }
    }

}
