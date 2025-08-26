using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System
{
    class ExceptionHandling
    {
    }
    public class InvalidMarksException : Exception
    {
       public InvalidMarksException(string message) : base(message) { }
    }
}
