using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{
    class Program
    {
        static void Main(string[] args)
        {
            Database data = new Database();

            // Students
            Student s1 = new Student(1, "Ravi", 10, new List<int> { 85, 90, 80 }, 80);
            Student s2 = new Student(2, "Priya", 10, new List<int> { 95, 88, 70 }, 72);
            Student s3 = new Student(3, "Kiran", 9, new List<int> { 60, 75, 50 }, 65);
            Student s4 = new Student(4, "Anita", 9, new List<int> { 78, 82, 85 }, 88);
            Student s5 = new Student(5, "Manoj", 10, new List<int> { 90, 92, 89 }, 92);
            Student s6 = new Student(6, "Deepa", 9, new List<int> { 70, 68, 72 }, 75);
            Student s7 = new Student(7, "Suresh", 10, new List<int> { 88, 84, 91 }, 87);
            Student s8 = new Student(8, "Lakshmi", 8, new List<int> { 65, 72, 60 }, 68);
            Student s9 = new Student(9, "Arjun", 8, new List<int> { 55, 60, 58 }, 60);
            Student s10 = new Student(10, "Meena", 10, new List<int> { 92, 95, 93 }, 95);
            Student s11 = new Student(11, "Rahul", 10, new List<int> { 76, 80, 79 }, 82);
            Student s12 = new Student(12, "Geeta", 8, new List<int> { 82, 85, 80 }, 90);
            Student s13 = new Student(13, "Vikram", 10, new List<int> { 67, 72, 70 }, 73);
            Student s14 = new Student(14, "Shreya", 10, new List<int> { 90, 85, 92 }, 94);
            Student s15 = new Student(15, "Naveen", 9, new List<int> { 45, 55, 50 }, 55);
            Student s16 = new Student(16, "Kavya", 9, new List<int> { 88, 92, 85 }, 91);
            Student s17 = new Student(17, "Ajay", 8, new List<int> { 72, 75, 70 }, 78);
            Student s18 = new Student(18, "Sneha", 10, new List<int> { 94, 96, 98 }, 97);
            Student s19 = new Student(19, "Varun", 9, new List<int> { 64, 60, 66 }, 62);
            Student s20 = new Student(20, "Pooja", 10, new List<int> { 85, 87, 83 }, 89);

            // Subscribe event
            foreach (var student in new[] { s1,s2,s3,s4,s5,s6,s7,s8,s9,s10,
                                s11,s12,s13,s14,s15,s16,s17,s18,s19,s20 })
            {
                student.OnLowAttendance += ShowWarning;
                data.AddStudent(student);
            }

            //Faculties
            data.AddFaculty(new Faculty(1, "Mr. Sharma", "Math"));
            data.AddFaculty(new Faculty(2, "Ms. Rani", "English"));
            data.AddFaculty(new Faculty(3, "Mr. Iyer", "Science"));
            data.AddFaculty(new Faculty(4, "Mrs. Das", "Math"));
            data.AddFaculty(new Faculty(5, "Mr. Rao", "English"));
            data.AddFaculty(new Faculty(1, "Mr. Sharma", "Science"));
            data.AddFaculty(new Faculty(2, "Ms. Rani", "Math"));

            //Course
            data.AddCourse(new Course(1, "Math"));
            data.AddCourse(new Course(2, "English"));
            data.AddCourse(new Course(3, "Science"));

            Console.WriteLine("Display available Courses");
            foreach(var item in data.GetCourses())
            {
                Console.WriteLine($"{item.CourseId} - {item.CourseName}");
            }
            //EVENTS AND DELEGATE
            PerformaceDelegate passFail = student =>
            {
                return student.GetTotalMark() >= 250;
            };
            Console.WriteLine("\nDisplay Fail Student Info");
            foreach (var stu in data.GetStudents())
            {
                if (!stu.CheckPerformance(passFail))
                {
                    stu.DisplayInfo();   
                }
                Console.WriteLine();
                //stu.DisplayInfo();
                //bool result = stu.CheckPerformance(passFail);
                //Console.WriteLine(result ? "Pass\n" : "Fail\n");
            }

            //LINQ
            var stuByMarks = data.GetStudents().OrderBy(s => s.GetTotalMark());
            var FacultyCount = data.GetFaculties().Count();
            var StuClass = data.GetStudents().GroupBy(s => s.Standard);

            Console.WriteLine("\nStudent List based on marks");
            foreach(var item in stuByMarks)
            {
                Console.WriteLine($"{item.Name} - {item.TotalMarks}");
            }

            Console.WriteLine($"\nFaculty Count - {FacultyCount}");

            Console.WriteLine("\nGroup by Standard");

            foreach(var item in StuClass)
            {
                Console.WriteLine($"Standard: {item.Key}");
            }

            //Fetch particular student details
            Console.WriteLine("Enter Student Number to fetch details: (1-20)");
            int rollNum = Convert.ToInt32(Console.ReadLine());
            var stuDetail = data.GetStudents().Where(s => s.Id == rollNum).Select(s => new { s.Name, s.Id, s.Standard }).FirstOrDefault();
            if(stuDetail != null)
            {
                Console.WriteLine($"Student Id: {stuDetail.Id}\nStudent Name: {stuDetail.Name}\nStandard: {stuDetail.Standard}");
            }
            

            Console.ReadLine();
        }

        static void ShowWarning(string msg)
        {
            Console.WriteLine(msg);
        }
    }
}
