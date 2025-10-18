using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please Enter Name");
            string Name = Console.ReadLine();

            string[] NameStudents = new string[2];
            NameStudents[0] = "Ali";
            NameStudents[1] = "Moein";
            Students students = new Students();
            students.Name(Name, NameStudents);
            Console.ReadKey();
        }
    }
}
