using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Entity.Dto
{
    public abstract class Results
    {
        public List<Errors> Errors { get; set; } = new List<Errors>();
        public bool IsError => Errors != null && Errors.Count > 0;
    }

    public class Results<T> : Results
    {
        public T Response { get; set; }
        public string WarningMessage { get; set; }

    }
}
