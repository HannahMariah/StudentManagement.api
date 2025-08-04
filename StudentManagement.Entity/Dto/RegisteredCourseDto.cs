using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Entity.Dto
{
    public class RegisteredCourseDto
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string Status { get; set; }
        public DateTime AppliedOn { get; set; }
    }
}
