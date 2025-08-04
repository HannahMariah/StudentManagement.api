using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Entity.Models
{
    [Table("ApplicationStatus")]
    public class ApplicationStatus
    {
        [Key]
        public int StatusId { get; set; }      
        public string StatusName { get; set; } 
    }
}
