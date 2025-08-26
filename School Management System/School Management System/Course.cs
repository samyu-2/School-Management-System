using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{
    class Course
    {
        public int CourseId;
        public string CourseName;

        public Course(int id, string cName)
        {
            this.CourseId = id;
            this.CourseName = cName;
        }
    }
}
