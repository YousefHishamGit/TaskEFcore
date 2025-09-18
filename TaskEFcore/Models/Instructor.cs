using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskEFcore.Models
{
    internal class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int bouns { get; set; }
        public int Salary { get; set; }
        public int hourRate { get; set; }
        public string address { get; set; }

        public Department Department { get; set; } = null!;


    }
}
