using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{

    public delegate bool PerformaceDelegate(Student student);
    public class Student : Person 
    {
        private readonly List<int> Marks;
        public IReadOnlyList<int> _Marks => Marks;
        public int Standard;
        private double Attendance { get; set; }

        public event Action<string> OnLowAttendance;

        public int TotalMarks => _Marks.Sum();
        public int Eng => _Marks.ElementAtOrDefault(0);
        public int Math => Marks.ElementAtOrDefault(1);
        public int Sci => Marks.ElementAtOrDefault(2);

        public Student(int id, string name, int standard, List<int> mark, double attendance)
        {
            this.Id = id;
            this.Name = name;
            this.Standard = standard;
            
            try
            {
                isValid(mark);
                
                this.Marks = new List<int>(mark);
                this.Attendance = attendance;

                if(attendance < 75)
                {
                    OnLowAttendance?.Invoke($"{Name} has Low attendance {Attendance}%");
                }
            }            
            catch (InvalidMarksException e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Student Id: {Id}\n" + $"Student Name: {Name}\n" + $"Standard: {Standard}");
        }

        public static void isValid(List<int> mark)
        {
            foreach(var m in mark)
            {
                if(m > 100 || m < 0)
                {
                    throw new InvalidMarksException("Each subject mark must be between 0 and 100");
                }
            }
        }

        public int GetTotalMark()
        {
            int total = 0;
            foreach(var m in Marks)
            {
                total += m;
            }
            return total;
        }

        public bool CheckPerformance(PerformaceDelegate del)
        {
            return del(this);
        }
    }
}
