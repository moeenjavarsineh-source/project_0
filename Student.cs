using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project._0
{
    internal class Students
    {
        public void Name(string Name, string[] NameStudents)
        {
            for (int i = 0; i < NameStudents.Length; i++)
            {
                if (Name == NameStudents[i])
                {
                    Console.WriteLine("OK");
                    break;
                }
                else if(Name != NameStudents[i])
                {
                    Console.WriteLine("NO");
                    break;
                }

            }
        }
    }
}
