using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Entity.Dto
{
    public class AssignRoleDto
    {
        [Required]
        public string RoleName { get; set; }
        public bool IsSelected { get; set; }
    }
}
