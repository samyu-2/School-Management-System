using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{
    class Faculty : Person
    {
        public string Subject;
        public Faculty(int id, string name, string subject)
        {
            this.Id = id;
            this.Name = name;
            this.Subject = subject;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Faculty Id: {Id}\n" +
                $"Faculty Name: {Name}\n" +
                $"Subject: {Subject}\n");
        }
    }
}
