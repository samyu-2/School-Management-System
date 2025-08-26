using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{
    class Database
    {
        private List<Student> students = new List<Student>();
        private List<Faculty> faculties = new List<Faculty>();
        private List<Course> courses = new List<Course>();


        public void AddStudent(Student student) => students.Add(student);
        public void AddFaculty(Faculty faculty) => faculties.Add(faculty);
        public void AddCourse(Course course) => courses.Add(course);


        public List<Student> GetStudents() => new List<Student>(students);
        public List<Faculty> GetFaculties() => new List<Faculty>(faculties);
        public List<Course> GetCourses() => new List<Course>(courses);
    }
}
