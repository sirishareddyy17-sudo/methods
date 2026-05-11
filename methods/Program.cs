using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace methods
{
    internal class Program
    {
        //method with no parameters and no return values//

        public void Greet()
        {
            Console.WriteLine("hello,welcome to methods!");
        }
        public void Add()
        {
            Console.WriteLine("addition of two numbers:");
        }

        static void Main(string[] args)
        {
            Program program=new Program();
            program.Add();
            program.Greet();

        }
    }
}
