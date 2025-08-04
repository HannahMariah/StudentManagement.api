using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Entity.Models
{
    [Table("Application")]
    public class Application
    {
        [Key]
        public int ApplicationId { get; set; }

        public int StudentId { get; set; }  //FK
        public Student Student { get; set; }

        public int CourseId { get; set; }   //FK
        public Course Course { get; set; }

        public DateTime ApplicationDate { get; set; }

        public int StatusId { get; set; }
        public ApplicationStatus Status { get; set; }

    }
}
