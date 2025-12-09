using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bom.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Courses> Courses { get; set; }
    }
}
